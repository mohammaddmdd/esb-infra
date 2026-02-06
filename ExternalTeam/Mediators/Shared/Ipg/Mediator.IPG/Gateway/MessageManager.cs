using System;
using System.Collections;
using System.Threading;
using System.Net.Sockets;
using System.Net;
using Fanap.IPG.Common.Exceptions;
using IPG.Gateway.SwitchMessages;
using IPG.CommonLibrary;
using System.Collections.Generic;
using System.Linq;
using Fanap.IPG.Common;
using Fanap.IPG.Common.IPGApplication;
using System.Diagnostics;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.IPG.Shareds;

namespace IPG.Gateway
{
    public class MessageManager
    {
        private static readonly Hashtable _threadpool = Hashtable.Synchronized(new Hashtable(800));
        private static readonly Hashtable _messagepool = Hashtable.Synchronized(new Hashtable(800));
        public static readonly List<MessageManager> _comunicators = new List<MessageManager>();
        private static readonly Semaphore _messageBufferMutex = new Semaphore(1, 1);
        private static readonly Semaphore _threadPoolMutex = new Semaphore(1, 1);
        private static readonly Semaphore _messagePoolMutex = new Semaphore(1, 1);
        private static readonly Hashtable _messageBuffer = new Hashtable(10);
        //todo: check if moving this to redis is required or not
        private static IGatewaySetting Settings => SettingsManagement.GetSettings<IGatewaySetting>();


        private static string _noResponseStartTime;
        private static volatile bool _sendMsgToSwitch = true;
        private readonly int _sendingPort;
        private readonly int _listeningPort;
        private readonly string _sendingServer;
        private readonly Socket _listener;

        private Socket _sender;
        private AsyncCallback pfnWorkerCallBack;

        private readonly string[] _messageKinds; // Allowed MessageKinds(TransKind) -- if it is null,it means All MessageKinds is allowed
        private readonly string[] _mTerminals;   // Allowed ModernTerminals   -- if it is null,it means All ModernTerminals is allowed
        private readonly bool? _inBankTransaction; // Null = All Cards(InBank and Shetab), true = only InBank tranactions allowed, false = only Shetab transactions allowed
        private readonly string[] _bankBins;
        public MessageManager(int sendingPort, int listeningPort, string sendingServer, string[] messageKinds, string[] modernTerminals, bool? inBankTransaction, string[] bankBins)
        {
            _sendingPort = sendingPort;
            _sendingServer = sendingServer;
            _listeningPort = listeningPort;
            _messageKinds = messageKinds;
            _mTerminals = modernTerminals;
            _inBankTransaction = inBankTransaction;
            _bankBins = bankBins;
            try
            {
                if (!_comunicators.Exists(c => c._listeningPort == listeningPort))
                {
                    var ipLocal = new IPEndPoint(IPAddress.Any, _listeningPort);
                    _listener = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

                    BindPort(ipLocal);
                }
            }
            catch (Exception ex)
            {
                ex.Data.Add("sendingPort", sendingPort);
                ex.Data.Add("listeningPort", listeningPort);
                ex.Data.Add("sendingServer", sendingServer);
                ex.Data.Add("messageKinds", messageKinds);
                ex.Data.Add("modernTerminals", modernTerminals);
                StaticLogger.Logger.Error(ex, "In MessageManager Constractor");
            }
        }

        private static int _tryToBindPortCounter;
        private void BindPort(IPEndPoint ipEndPoint)
        {
            _tryToBindPortCounter++;
            try
            {
                _listener.Bind(ipEndPoint);
                _listener.Listen(Settings.SocketBackLog);
                _listener.BeginAccept(OnClientConnect, null);
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Warning(ex, $"Try to bind listening Address:{ipEndPoint.Address}, port: {ipEndPoint.Port}, TryCounter: {_tryToBindPortCounter}");
                Thread.Sleep(10000);
                BindPort(ipEndPoint);
            }
        }

        private void OnClientConnect(IAsyncResult asyn)
        {
            try
            {
                Socket clinet = _listener.EndAccept(asyn);
                _listener.BeginAccept(OnClientConnect, null);
                StaticLogger.Logger.Information(string.Format("New interface connected from: {0} to:{1}", clinet.RemoteEndPoint, clinet.LocalEndPoint));
                WaitForData(clinet);
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex,ex.Message);
            }
        }
     
        private void WaitForData(Socket soc)
        {
            try
            {
                if (pfnWorkerCallBack == null)
                    pfnWorkerCallBack = new AsyncCallback(OnDataReceived);
                CSocketPacket theSocPkt = new CSocketPacket(soc.Available) { ClientSocket = soc };
                soc.BeginReceive(theSocPkt.DataBuffer, 0, theSocPkt.DataBuffer.Length, SocketFlags.None, pfnWorkerCallBack, theSocPkt);
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Warning(ex, "WaitForData");
            }
        }

        public void OnDataReceived(IAsyncResult asyn)
        {
            var theSockId = (CSocketPacket)asyn.AsyncState;
            try
            {
                if (theSockId.ClientSocket.Available == 0 && theSockId.DataBuffer.Length == 0)
                {
                    StaticLogger.Logger.Information("Available & DataBuffer is Empty");
                    theSockId.ClientSocket.Send(new byte[] { 0 });
                }
                try
                {
                    var iRx = theSockId.ClientSocket.EndReceive(asyn);
                    var remoteSender = (IPEndPoint)theSockId.ClientSocket.RemoteEndPoint;
                    if (iRx > 0)
                    {
                        var coddedMessage = theSockId.DataBuffer;
                        StaticLogger.Logger.Information($"New Binary Message Recived #{Cryptography.ByteArrayToHexString(coddedMessage)}#");

                        if (!string.IsNullOrEmpty(_noResponseStartTime) || !_sendMsgToSwitch)
                        {
                            StaticLogger.Logger.Information($"OnDataReceived ==> SendMessageToSwitch is {_sendMsgToSwitch} and noResponseStartTime is {_noResponseStartTime}");
                            _noResponseStartTime = string.Empty;
                            _sendMsgToSwitch = true;
                            StaticLogger.Logger.Information(string.Format("OnDataReceived ==> SentMessageToSwitch is true and noResponseStartTime is empty."));
                        }

                        try
                        {
                            _messageBufferMutex.WaitOne();

                            DataPacket message = null;
                            if (_messageBuffer[remoteSender] == null)
                            {
                                int offset = 0;
                                int length = Cryptography.GetMessageLength(coddedMessage, ref offset);
                                message = new DataPacket(length);
                                message.AddData(coddedMessage, ref offset);
                                while (offset < coddedMessage.Length)
                                {
                                    if (message.IsFinished)
                                    {
                                        StaticLogger.Logger.Information($"Splited Message is #{message.Message}#");

                                        var returnMsg = ReturnMessage.FromXML(message.Message);
                                        if (returnMsg != null)
                                        {
                                            AddMessageToPool(returnMsg);
                                            ResumeThread(returnMsg.ReferenceNumber);
                                        }
                                    }
                                    length = Cryptography.GetMessageLength(coddedMessage, ref offset);
                                    message = new DataPacket(length);
                                    message.AddData(coddedMessage, ref offset);
                                }
                                if (message.IsFinished)
                                {
                                    string toBeLoggedMessage = message.Message;
                                    if (message.Message.Contains("<Code>1007</Code>") || message.Message.Contains("<Code>3003</Code>"))
                                        toBeLoggedMessage = message.Message.MaskForbiddenValues();

                                    StaticLogger.Logger.Information(string.Format("Splited Message is #{0}#", toBeLoggedMessage));
                                    ReturnMessage returnMsg = ReturnMessage.FromXML(message.Message);
                                    if (returnMsg != null)
                                    {
                                        AddMessageToPool(returnMsg);
                                        ResumeThread(returnMsg.ReferenceNumber);
                                    }
                                }
                                else
                                    _messageBuffer[remoteSender] = message;
                            }
                            else
                            {
                                int offset = 0;
                                int length;
                                message = (DataPacket)_messageBuffer[remoteSender];
                                message.AddData(coddedMessage, ref offset);
                                while (offset < coddedMessage.Length)
                                {
                                    if (message.IsFinished)
                                    {
                                        StaticLogger.Logger.Information(string.Format("Splited Message is #{0}#", message.Message));
                                        ReturnMessage returnMsg = ReturnMessage.FromXML(message.Message);
                                        if (returnMsg != null)
                                        {
                                            AddMessageToPool(returnMsg);
                                            ResumeThread(returnMsg.ReferenceNumber);
                                        }
                                    }
                                    length = Cryptography.GetMessageLength(coddedMessage, ref offset);
                                    message = new DataPacket(length);
                                    message.AddData(coddedMessage, ref offset);
                                }
                                if (message.IsFinished)
                                {
                                    StaticLogger.Logger.Information(string.Format("Splited Message is #{0}#", message.Message));
                                    ReturnMessage returnMsg = ReturnMessage.FromXML(message.Message);
                                    if (returnMsg != null)
                                    {
                                        AddMessageToPool(returnMsg);
                                        ResumeThread(returnMsg.ReferenceNumber);
                                    }
                                    _messageBuffer[remoteSender] = null;
                                }
                                else
                                    _messageBuffer[remoteSender] = message;
                            }
                            //_messageBufferMutex.Release();
                        }
                        catch (Exception ex)
                        {
                            StaticLogger.Logger.Error(ex, "On OnDataReceived - Reading Data1");
                        }
                        finally
                        {
                            _messageBufferMutex.Release();
                        }
                    }
                    else if (_messageBuffer[remoteSender] != null)
                    {
                        StaticLogger.Logger.Warning("Delete Message from buffer unormally");
                        _messageBuffer[remoteSender] = null;
                    }
                }
                catch (ObjectDisposedException)
                {
                }
                catch (SocketException se)
                {
                    StaticLogger.Logger.Error(se, "OnDataReceived");
                }
                catch (Exception ex)
                {
                    StaticLogger.Logger.Error(ex, "On OnDataReceived - Reading Data2");
                }
                WaitForData(theSockId.ClientSocket);
            }
            catch (SocketException ex)
            {
                StaticLogger.Logger.Warning(ex, "OnDataReceived: Socket close from switch");
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Warning(ex, "OnDataReceived: Unknown Error");
            }
        }

        public bool SendMessage(RequestMessage msg)
        {
            try
            {
                if (_sender == null)
                {
                    _sender = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                    _sender.Connect(_sendingServer, _sendingPort);
                }

                if (!_sender.Connected || ((IPEndPoint)_sender.LocalEndPoint).Address.Equals(new IPAddress(0)))
                {
                    if (_sender.Connected)
                    {
                        _sender.Shutdown(SocketShutdown.Both);
                    }
                    _sender.Close();
                    _sender = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                    _sender.Connect(_sendingServer, _sendingPort);
                }
                string xmlMsg = msg.ToXML(true);               

                _sender.Send(Cryptography.EncodeMessage(xmlMsg));

                return true;
            }
            catch (Exception ex)
            {
                ex.Data.Add("sendingPort", _sendingPort);
                ex.Data.Add("listeningPort", _listeningPort);
                ex.Data.Add("sendingServer", _sendingServer);
                ex.Data.Add("msg.Code", msg.Code);
                //iman:to handle hexadecimal value 0xBF, cannot be included in a name. Line 2, position 23. exception
                ex.Data.Add("msg.ReferenceNumber", msg.ReferenceNumber);
                ex.Data.Add("msg.DestCommandID", msg.DestCommandID);
                ex.Data.Add("msg.MerchantCode", msg.MerchantCode);
                ex.Data.Add("msg.SeqCounter", msg.SeqCounter);
                ex.Data.Add("msg.Track2", msg.Track2);

                StaticLogger.Logger.Error(ex, "SendMessage");
                return false;
            }
        }       
        public static ReturnMessage Send(FinancialMessage message)
        {
            ReturnMessage result = null;
            Semaphore threadSemaphore = new Semaphore(0, 1);
            try
            {
                if (_sendMsgToSwitch)
                {
                    if (!string.IsNullOrEmpty(_noResponseStartTime) && DateTime.Now.Subtract(Convert.ToDateTime(_noResponseStartTime)).TotalMinutes >= Settings.NoResFromSwDurToNotSendNewMsg)
                    {
                        _sendMsgToSwitch = false;
                        StaticLogger.Logger.Information(string.Format("Send function ==> reached to noResponseFromSwDur. SendMessageToSwitch flag was changed to false.noResponseStartTime is {0} and noResponseFromSwDur is {1} - CommandId:{3}", _noResponseStartTime, Settings.NoResFromSwDurToNotSendNewMsg, message.Code));

                        foreach (string mobileNumber in Settings.TimeOutMobiles.ToSafeString().Split(','))
                        {
                           // (new UserManager()).SendSMSMessage(mobileNumber, string.Format(Settings.DontSendMessageToSwitchSMSText, Settings.NoResFromSwDurToNotSendNewMsg, Settings.DontSentMsgToSwDuration));
                        }

                        throw new LocalException("Dont sent new message to switch", MessageText.SWITCH_DOSE_NOT_ANSWER, "NoResponseStartTime", _noResponseStartTime, "Now", DateTime.Now);
                    }
                }
                else
                {
                    if (DateTime.Now.Subtract(Convert.ToDateTime(_noResponseStartTime)).TotalMinutes > Settings.NoResFromSwDurToNotSendNewMsg + Settings.DontSentMsgToSwDuration)
                    {
                        //StaticLogger.Logger.Information(string.Format("Send function ==> NoResponseStartTime is:{0} and dontSendMsgDuration is:{1} ", _noResponseStartTime,Settings.DontSentMsgToSwDuration));
                        _sendMsgToSwitch = true;
                        _noResponseStartTime = string.Empty;
                        StaticLogger.Logger.Information(string.Format("Send function ==> dontSendMsgDuration was passed. SendMessageToSwitch flag was changed to true. NoResponseStartTime is empty - CommandId:{0}", message.Code));
                    }
                    else
                        throw new LocalException("Dont sent new message to switch", MessageText.SWITCH_DOSE_NOT_ANSWER, "NoResponseStartTime", _noResponseStartTime, "Now", DateTime.Now);
                }

                AddWatingThread(message.ReferenceNumber, threadSemaphore);
                bool signalReceived = false;

                var stopWatch = Stopwatch.StartNew();

                if (GetComunicator(message).SendMessage(message))
                {
                    StaticLogger.Logger.Information(string.Format("Sending message:#{0}# - CommandId:{1}", message, message.Code));
                    signalReceived = threadSemaphore.WaitOne(Settings.WaitingForAnswer);
                }
                else
                {
                    StaticLogger.Logger.Information(string.Format("Cannot send message:#{0}# - CommandId:{1}", message, message.Code));
                    ResumeThread(message.ReferenceNumber);
                    signalReceived = true;
                }
                stopWatch.Stop();

                if (!signalReceived)
                {
                    StaticLogger.Logger.Information(string.Format("Message dose not answered - ServiceResTime:{0}ms - Message:#{1}# - CommandId:{2}", stopWatch.ElapsedMilliseconds, message, message.Code));

                    if (string.IsNullOrEmpty(_noResponseStartTime))
                    {
                        _noResponseStartTime = DateTime.Now.ToString();
                        StaticLogger.Logger.Information(string.Format("Send function ==> SendMessageToSwitch: NoResponseStartTime is {0} - ServiceResTime:{1}ms - CommandId:{2}", _noResponseStartTime, stopWatch.ElapsedMilliseconds, message.Code));
                    }

                    if (message.IsReversible)
                    {
                        //StaticLogger.Logger.Information(string.Format("Try to send reverse for reversible message with RN: {0}", message.ReferenceNumber));
                        PrepareTransactionForReverse(message.ReferenceNumber, Convert.ToDateTime(message.TransactionDate), message, null);
                        //ResumeThread(message.ReferenceNumber);                        
                        //Thread reverseThread = new Thread(SendReverseMSG);
                        //ReverseMessage revMsg = message.ToReverseMSG();
                        //reverseThread.Start(revMsg);
                    }
                    else
                    {
                        ResumeThread(message.ReferenceNumber);
                        StaticLogger.Logger.Information(string.Format("Message is not reversible RN: {0} - ServiceResTime:{1}ms - CommandId:{2}", message.ReferenceNumber, stopWatch.ElapsedMilliseconds, message.Code));
                    }
                }
                else
                {
                    result = GetMessageFromPool(message.ReferenceNumber, true);
                    //TODO : check if result is null?
                    if (result == null) StaticLogger.Logger.Warning(string.Format("Send=> GetMessageFromPool return Null RN: {0} - ServiceResTime:{1}ms - CommandId:{2}", message.ReferenceNumber, stopWatch.ElapsedMilliseconds, message.Code));

                    StaticLogger.Logger.Information(string.Format("Message Received RN: {0} - ServiceResTime:{1}ms - ResMessage:{2} - CommandId:{3}", message.ReferenceNumber, stopWatch.ElapsedMilliseconds, result.ToJson(), message.Code));
                }
            }
            catch (LocalException ex)
            {
                StaticLogger.Logger.Warning(ex, $@"SendMessage - CommandId:{message?.Code}");
                result = null;
            }
            catch (Exception ex)
            {
                ResumeThread(message.ReferenceNumber);
                StaticLogger.Logger.Error(ex, $@"MessageManager.Send() - CommandId:{message?.Code}");
            }
            return result;
        }

        private static void SendReverseMSG(object message)
        {
            bool signalReceived = false;
            int counter = 0;
            try
            {
                ReverseMessage msg = (ReverseMessage)message;
                StaticLogger.Logger.Information(string.Format("Trying to send reverse message RN: {0}, message:#{1}#", msg.ReferenceNumber, msg));
                Semaphore threadSemaphore = GetSemaphore(msg.ReferenceNumber);
                if (threadSemaphore == null)
                {
                    ReturnMessage m = GetMessageFromPool(msg.ReferenceNumber, true);
                    if (m == null) StaticLogger.Logger.Error(string.Format("MessagePool dont have RealMessage RN: {0}, Semaphore is Null !!!!!!", msg.ReferenceNumber));
                    if (m != null && m.MainResult == RsCodeType.Success)
                    {
                        StaticLogger.Logger.Warning(string.Format("Received response from Switch while trying to reverse for message RN: {0}, with result: {1}", msg.ReferenceNumber, m.MainResult));
                        threadSemaphore = new Semaphore(0, 1);
                        AddWatingThread(msg.ReferenceNumber, threadSemaphore);
                    }
                }
                if (threadSemaphore != null)
                {
                    while (!signalReceived && counter < Settings.MaxReverseSendCount)
                    {
                        counter++;
                        StaticLogger.Logger.Information(string.Format("HEHE trying reverse {0} for message with RN: {1}", counter, msg.ReferenceNumber));
                        var stopWatch = Stopwatch.StartNew();
                        GetComunicator(msg).SendMessage(msg);
                        signalReceived = threadSemaphore.WaitOne(Settings.WaitingForReverse, false);
                        stopWatch.Stop();
                        if (signalReceived)
                        {
                            ReturnMessage m = GetMessageFromPool(msg.ReferenceNumber, false);
                            StaticLogger.Logger.Information(string.Format("Received response for reverseMessage with RN: {0} - SendRevMSGResTime:{1}ms - SendRevMSGResMessage:{2}", msg.ReferenceNumber, stopWatch.ElapsedMilliseconds, m.ToJson()));
                        }
                    }
                    if (!signalReceived && counter == Settings.MaxReverseSendCount)
                    {
                        StaticLogger.Logger.Information(string.Format("SendReverseMSG does not receive response after {0} tries", Settings.MaxReverseSendCount));
                        ResumeThread(msg.ReferenceNumber);
                    }
                }
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex, "MessageManager.SendReverseMSG()");
            }
        }

        public static ReturnMessage SendReverseMSGByRepeat(ReverseMessage message)
        {
            ReturnMessage result = null;
            bool signalReceived = false;
            try
            {
                ReverseMessage msg = (ReverseMessage)message;
                StaticLogger.Logger.Information(string.Format("SendReverseMSGByRepeat calledFromOthers RN: {0}, message:#{1}#", msg.ReferenceNumber, message));
                int counter = 0;
                Semaphore threadSemaphore = new Semaphore(0, 1);
                AddWatingThread(msg.ReferenceNumber, threadSemaphore);
                //if (threadSemaphore != null)
                //{
                while (!signalReceived && counter < Settings.MaxReverseSendCount)
                {
                    counter++;
                    StaticLogger.Logger.Information(string.Format("try SendReverseMSGByRepeat calledFromOthers, reverseCounter: {0}, RN: {1}", counter, msg.ReferenceNumber));
                    var stopWatch = Stopwatch.StartNew();
                    GetComunicator(msg).SendMessage(msg);
                    signalReceived = threadSemaphore.WaitOne(Settings.WaitingForReverse, false);
                    stopWatch.Stop();
                    if (signalReceived)
                    {
                        result = GetMessageFromPool(msg.ReferenceNumber, false);
                        StaticLogger.Logger.Information(string.Format("SendReverseMSGByRepeat calledFromOthers received response for reverseMessage RN: {0} - SendRevMSGRepResTime:{1}ms - SendRevMSGRepResMessage:{2}", msg.ReferenceNumber, stopWatch.ElapsedMilliseconds, result.ToJson()));
                    }
                }
                if (!signalReceived && counter == Settings.MaxReverseSendCount)
                {
                    StaticLogger.Logger.Information(string.Format("SendReverseMSGByRepeat calledFromOthers does not receive response after {0} tries", Settings.MaxReverseSendCount));
                    ResumeThread(msg.ReferenceNumber);
                }
                //}
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex, "static MessageManager.SendReverseMSG()");
            }
            return result;
        }

        public static ReturnMessage SendOneReverseMSG(ReverseMessage message)
        {
            ReturnMessage result = null;
            bool signalReceived = false;
            try
            {
                ReverseMessage msg = message;
                Semaphore threadSemaphore = new Semaphore(0, 1);
                AddWatingThread(msg.ReferenceNumber, threadSemaphore);

                StaticLogger.Logger.Information(string.Format("try SendOneReverseMSG calledFromOthers,RN: {0}", msg.ReferenceNumber));
                var stopWatch = Stopwatch.StartNew();
                if (GetComunicator(msg).SendMessage(msg))
                {
                    StaticLogger.Logger.Information(string.Format("SendingOneReverseMSG message:#{0}#", message));
                    signalReceived = threadSemaphore.WaitOne(Settings.WaitingForReverse, false);
                }
                else
                    StaticLogger.Logger.Information(string.Format("Cannot send reverseMessage:#{0}#.", message));

                stopWatch.Stop();

                if (signalReceived)
                {
                    result = GetMessageFromPool(msg.ReferenceNumber, false);
                    StaticLogger.Logger.Information(string.Format("SendOneReverseMSG calledFromOthers received response for reverseMessage RN: {0} - SendOneRevMSGResTime:{1}ms - ResMessage:{2}", msg.ReferenceNumber, stopWatch.ElapsedMilliseconds, result.ToJson()));
                }
                else
                {
                    StaticLogger.Logger.Information(string.Format("SendOneReverseMSG calledFromOthers does not receive response ReverseResTime:{0}ms", stopWatch.ElapsedMilliseconds));
                    ResumeThread(msg.ReferenceNumber);
                }
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex, "static MessageManager.SendOneReverseMSG()");
            }
            return result;
        }


        private static void ResumeThread(string referenceNumber)
        {
            try
            {
                Semaphore suspendThreadSemaphore = GetSemaphore(referenceNumber);
                if (suspendThreadSemaphore == null)
                {
                    StaticLogger.Logger.Warning(string.Format("ResumeThread=> Semaphore is Null!!!! RN: {0}", referenceNumber));
                    ReturnMessage message = GetMessageFromPool(referenceNumber, true);
                    if (message != null)
                    {
                        if (message.Result == (int)MessageResult.Success && Utility.IsReversibleMessage((MessageCode)message.Code))
                        {
                            StaticLogger.Logger.Information("ResumeThread=> GetMessageFromPool return success message. Retry to prepareTransactionForReverse, referenceNumber: " + referenceNumber);
                            PrepareTransactionForReverse(message.ReferenceNumber, Convert.ToDateTime(message.TransactionDate), null, message);
                        }
                        else
                        {
                            StaticLogger.Logger.Information(string.Format("ResumeThread=> GetMessageFromPool return unsuccess message with RN: {0}", referenceNumber));
                        }
                        //ReverseMessage rmessage = new RReverseMessage(message);
                        //AddMessageToPool(message);
                        //Thread reverseThread = new Thread(SendReverseMSG);
                        //reverseThread.Start(rmessage);
                    }
                    else
                    {
                        StaticLogger.Logger.Warning(string.Format("ResumeThread=> GetMessageFromPool return Null, Message maybe exist in MessagePool!!!! RN: {0}", referenceNumber));
                    }
                }
                else
                {
                    suspendThreadSemaphore.Release();
                    _threadpool.Remove(referenceNumber);
                    StaticLogger.Logger.Information(string.Format("Thread resumed successfully with RN: {0}, threadPoolCount: {1}", referenceNumber, _threadpool.Count));
                }
            }
            catch (LocalException ex)
            {
                StaticLogger.Logger.Warning(ex, string.Format("in ResumeThread RN: {0}", referenceNumber));
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex, string.Format("in ResumeThread RN: {0}", referenceNumber));
            }

        }

        private static void AddMessageToPool(ReturnMessage newMessage)
        {
            try
            {
                bool needAddNewMessage = true;
                ReturnMessage previousMessage = (ReturnMessage)_messagepool[newMessage.ReferenceNumber];
                if (previousMessage != null)
                {
                    if (previousMessage.Code < 2000)
                    {
                        if (newMessage.Code > 2000)
                        {
                            GetMessageFromPool(previousMessage.ReferenceNumber, true);
                            needAddNewMessage = false;
                            StaticLogger.Logger.Warning(string.Format("AddMessageToPool --> RealMessage remain, NewMessage is Reverse, RN: {0}", newMessage.ReferenceNumber));
                        }
                        else
                        {
                            StaticLogger.Logger.Error(string.Format("WHY???! AddMessageToPool --> RealMessage remain, NewMessage is Real!, RN: {0}", newMessage.ReferenceNumber));
                        }
                    }
                    else
                    {
                        if (newMessage.Code > 2000)
                        {
                            GetMessageFromPool(previousMessage.ReferenceNumber, false);
                            needAddNewMessage = false;
                            StaticLogger.Logger.Warning(string.Format("AddMessageToPool --> ReverseMessage remain, NewMessage is Reverse, RN: {0}", newMessage.ReferenceNumber));
                        }
                        else
                        {
                            StaticLogger.Logger.Error(string.Format("WHY???! AddMessageToPool --> ReverseMessage remain, NewMessage is Real!, RN: {0}", newMessage.ReferenceNumber));
                        }
                    }
                }
                if (needAddNewMessage)
                {
                    try
                    {
                        _messagePoolMutex.WaitOne();
                        _messagepool.Add(newMessage.ReferenceNumber, newMessage);
                    }
                    catch (Exception ex)
                    {
                        StaticLogger.Logger.Error(ex, "AddMessageToPool");
                    }
                    finally
                    {
                        _messagePoolMutex.Release();
                        StaticLogger.Logger.Information("Message Added RN: " + newMessage.ReferenceNumber + ", messagePoolCount: " + _messagepool.Count);
                    }
                }
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Warning(ex, "AddMessageToPool");
            }
        }
        internal static ReturnMessage GetMessageFromPool(string referenceNumber, bool isReal)
        {
            ReturnMessage result = null;
            try
            {
                result = (ReturnMessage)_messagepool[referenceNumber];
                if (result != null)
                {
                    if (isReal && result.Code > 2000 && result.Code != 3003) throw new LocalException("Real Section trying to get a Reverse Message", "", "RN:", referenceNumber);
                    if (!isReal && result.Code < 2000)
                    {
                        if (result.Result == (int)MessageResult.Success && Utility.IsReversibleMessage((MessageCode)result.Code))
                        {
                            StaticLogger.Logger.Information("GetMessageFromPool, Retry to prepareTransactionForReverse, referenceNumber: " + referenceNumber + ", isReal:" + isReal);

                            PrepareTransactionForReverse(result.ReferenceNumber, Convert.ToDateTime(result.TransactionDate), null, result);
                            //Thread reverseThread = new Thread(SendReverseMSG);
                            //ReverseMessage revMsg = new RReverseMessage(result);
                            //reverseThread.Start(revMsg);
                        }
                        throw new LocalException("Reverse Section trying to get a Real Message", "", "RN:", referenceNumber);
                    }
                    _messagepool.Remove(referenceNumber);
                    StaticLogger.Logger.Information(string.Format("Answer of message successfully deleted from MessagePool RN: {0}, messagePoolCount: {1}", referenceNumber, _messagepool.Count));
                }
            }
            catch (Exception ex)
            {
                LocalException localException = ex as LocalException;
                if (localException != null && result != null && result.Code > 2000)
                {
                    _messagepool.Remove(referenceNumber);
                    StaticLogger.Logger.Information(string.Format("GetMessageFromPool on LocalException --> Answer of message successfully deleted from MessagePool RN: {0}, messagePoolCount: {1}", referenceNumber, _messagepool.Count));
                }
                result = null;
                StaticLogger.Logger.Warning(ex, "GetMessageFromPool");
            }
            return result;
        }
        internal static T GetMessageFromPool<T>(long referenceNumber, bool isReal)
        {
            T result = default(T);
            ReturnMessage message = null;

            try
            {
                message = (ReturnMessage)_messagepool[referenceNumber];
                if (message != null)
                {
                    if (isReal && message.Code > 2000 && message.Code != 3003) throw new LocalException("Real Section trying to get a Reverse Message", "", "RN:", referenceNumber);
                    if (!isReal && message.Code < 2000)
                    {
                        if (message.Result == (int)MessageResult.Success && Utility.IsReversibleMessage((MessageCode)message.Code))
                        {
                            StaticLogger.Logger.Information("GetMessageFromPool, Retry to prepareTransactionForReverse, referenceNumber: " + referenceNumber + ", isReal:" + isReal);

                            PrepareTransactionForReverse(message.ReferenceNumber, Convert.ToDateTime(message.TransactionDate), null, message);
                        }
                        throw new LocalException("Reverse Section trying to get a Real Message", "", "RN:", referenceNumber);
                    }
                    _messagepool.Remove(referenceNumber);
                    StaticLogger.Logger.Information(string.Format("Answer of message successfully deleted from MessagePool RN: {0}, messagePoolCount: {1}", referenceNumber, _messagepool.Count));

                    result = (T)(object)message;
                }
            }
            catch (Exception ex)
            {
                LocalException localException = ex as LocalException;
                if (localException != null && result != null && message.Code > 2000)
                {
                    _messagepool.Remove(referenceNumber);
                    StaticLogger.Logger.Information(string.Format("GetMessageFromPool on LocalException --> Answer of message successfully deleted from MessagePool RN: {0}, messagePoolCount: {1}", referenceNumber, _messagepool.Count));
                }
                StaticLogger.Logger.Warning(ex, "GetMessageFromPool");
            }
            return result;
        }

        internal static void AddWatingThread(string hashValue, Semaphore threadSemaphore)
        {
            try
            {
                _threadPoolMutex.WaitOne();
                _threadpool.Add(hashValue, threadSemaphore);
            }
            catch (Exception ex)
            {
                ex.Data.Add("hashValue", hashValue);

                StaticLogger.Logger.Warning(ex, "AddWatingThread");
            }
            finally
            {
                _threadPoolMutex.Release();
                StaticLogger.Logger.Information("Thread Added RN: " + hashValue + ", threadPoolCount: " + _threadpool.Count);
            }
        }
       
        private static Semaphore GetSemaphore(string referenceNumber)
        {
            Semaphore suspendThreadSemaphore = null;
            try
            {
                suspendThreadSemaphore = (Semaphore)_threadpool[referenceNumber];

            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex, "GetSemaphore");
            }
            return suspendThreadSemaphore;
        }
        
        public static void PrepareTransactionForReverse(string referenceNumber, DateTime transactionDate, FinancialMessage msg, ReturnMessage returnMessage)
        {

        }

        private static MessageManager GetComunicator(RequestMessage message)
        {
            MessageManager thisComunicators = null, defaultComunicator = null;

            for (int i = 0; i < _comunicators.Count && thisComunicators == null; i++)
            {
                if (_comunicators[i]._mTerminals == null)
                {
                    if (_comunicators[i]._messageKinds == null)
                    {
                        if (_comunicators[i]._bankBins == null)
                        {
                            if (!_comunicators[i]._inBankTransaction.HasValue)
                            {
                                defaultComunicator = _comunicators[i];
                                continue; // Default Switch
                            }
                            //else if (CheckInbankTrans(_comunicators[i]._inBankTransaction, message.CardNumber))
                            //    thisComunicators = _comunicators[i];
                        }
                        else
                            if (HaveBankBin(_comunicators[i]._bankBins, message.CardNumber))
                            thisComunicators = _comunicators[i];
                    }
                    else
                    {
                        if (HaveMessageKind(_comunicators[i]._messageKinds, message.Code))
                        {
                            if (_comunicators[i]._bankBins == null)
                            {
                                //if (!_comunicators[i]._inBankTransaction.HasValue || CheckInbankTrans(_comunicators[i]._inBankTransaction, message.CardNumber))
                                //    thisComunicators = _comunicators[i];
                            }
                            else
                                if (HaveBankBin(_comunicators[i]._bankBins, message.CardNumber))
                                thisComunicators = _comunicators[i];
                        }
                    }
                }
                else
                {
                    if (HaveTerminal(_comunicators[i]._mTerminals, message.ModernTerminalType))
                    {
                        if (_comunicators[i]._messageKinds == null)
                        {
                            if (_comunicators[i]._bankBins == null)
                            {
                                //if (!_comunicators[i]._inBankTransaction.HasValue || CheckInbankTrans(_comunicators[i]._inBankTransaction, message.CardNumber))
                                //    thisComunicators = _comunicators[i];
                                for (int j = i + 1; j < _comunicators.Count; j++)
                                {
                                    if ((_comunicators[j]._bankBins != null && HaveBankBin(_comunicators[j]._bankBins, message.CardNumber))
                                        && HaveTerminal(_comunicators[j]._mTerminals, message.ModernTerminalType))
                                    {
                                        thisComunicators = _comunicators[j];
                                        break;
                                    }
                                }
                            }
                            else
                                if (HaveBankBin(_comunicators[i]._bankBins, message.CardNumber))
                                thisComunicators = _comunicators[i];
                        }
                        else
                        {
                            if (HaveMessageKind(_comunicators[i]._messageKinds, message.Code))
                            {
                                if (_comunicators[i]._bankBins == null)
                                {
                                    //if (!_comunicators[i]._inBankTransaction.HasValue || CheckInbankTrans(_comunicators[i]._inBankTransaction, message.CardNumber))
                                    //    thisComunicators = _comunicators[i];

                                    for (int j = i + 1; j < _comunicators.Count; j++)
                                    {
                                        if ((_comunicators[j]._bankBins != null && HaveBankBin(_comunicators[j]._bankBins, message.CardNumber))
                                            && HaveTerminal(_comunicators[j]._mTerminals, message.ModernTerminalType) && HaveMessageKind(_comunicators[j]._messageKinds, message.Code))
                                        {
                                            thisComunicators = _comunicators[j];
                                            break;
                                        }
                                    }
                                }
                                else
                                    if (HaveBankBin(_comunicators[i]._bankBins, message.CardNumber))
                                    thisComunicators = _comunicators[i];
                            }
                        }
                    }
                }
            }

            if (thisComunicators == null)
                thisComunicators = defaultComunicator;

            StaticLogger.Logger.Information(string.Format("GetComunicator, sendingPort:{0}, ServerHost: {1}, listeningPort: {2} for MessageCode: {3}, ModernTerminalType: {4}", thisComunicators._sendingPort, thisComunicators._sendingServer, thisComunicators._listeningPort, message.Code, message.ModernTerminalType));
            return thisComunicators;
        }

        private static bool HaveBankBin(string[] bankBins, string cardNumber)
        {
            return (bankBins.Contains(cardNumber.Substring(0, 6)));
        }

        private static bool HaveMessageKind(string[] messageKinds, MessageCode messageCode)
        {
            return messageKinds.Contains(messageCode.GetEnumCode());
        }

        private static bool HaveTerminal(string[] mTerminals, ModernTerminal modernTerminal)
        {
            return mTerminals.Contains(modernTerminal.ToString());
        }

       
        internal class CSocketPacket
        {
            public Socket ClientSocket { get; set; }
            public byte[] DataBuffer { get; set; }

            public CSocketPacket(int size)
            {
                DataBuffer = new byte[size];
            }
        }

        internal class DataPacket
        {
            private byte[] CoddedMessage { get; set; }
            private string _decryptedMessage;
            private int iPointer { get; set; }
            public bool IsFinished { get { return iPointer == CoddedMessage.Length; } }
            public string Message
            {
                get
                {
                    if (_decryptedMessage == "" || _decryptedMessage == "ERRRORR")
                        _decryptedMessage = IsFinished ? Cryptography.DecodeMessage(CoddedMessage) : "ERRRORR";
                    return _decryptedMessage;
                }
            }

            public DataPacket(int length)
            {
                CoddedMessage = new byte[length];
                _decryptedMessage = "";
                iPointer = 0;
            }

            public void AddData(byte[] data, ref int offset)
            {
                int i = offset;
                for (; i < data.Length && iPointer < CoddedMessage.Length; i++)
                    CoddedMessage[iPointer++] = data[i];
                offset = i;
            }
        }

        public void ShutDown()
        {
            try
            {
                StaticLogger.Logger.Information("shutting down socket...");

                if (_listener.Connected)
                    _listener.Disconnect(true);

                if (_listener.IsBound)
                    _listener.Close();
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex,ex.Message);
            }
        }
    }
}