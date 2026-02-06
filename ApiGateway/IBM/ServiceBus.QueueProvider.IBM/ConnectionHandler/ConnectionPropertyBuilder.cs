using IBM.XMS;
using IBM.XMS.Client.WMQ;
using Microsoft.Extensions.Logging;
using ServiceBus.QueueProvider.IBM.ConnectionHandler;

internal class ConnectionPropertyBuilder
{
    static public void SetConnectionProperties(IConnectionFactory connectionFactory, Env.ConnVariables conn, ILogger logger)
    {
        //string ccdtURL = CheckForCCDT(conn, logger);
        //if (null != ccdtURL)
        //{
        //    logger.LogInformation("CCDT Environment setting found");
        //    connectionFactory.SetStringProperty(XMSC.WMQ_CCDTURL, ccdtURL);
        //}
        //else
        //{
            logger.LogInformation($"Connection string is {conn.ConnectionString}");
            
            connectionFactory.SetStringProperty(XMSC.WMQ_CONNECTION_NAME_LIST, conn.ConnectionString);
            connectionFactory.SetStringProperty(XMSC.WMQ_CHANNEL, conn.Channel);
            connectionFactory.SetIntProperty(XMSC.ASYNC_EXCEPTIONS, conn.AsyncExceptions);
            if (conn.ClientReconnect) 
            {
                connectionFactory.SetIntProperty(WmqConstants.WMQ_CLIENT_RECONNECT_OPTIONS, WmqConstants.WMQ_CLIENT_RECONNECT);
                connectionFactory.SetIntProperty(WmqConstants.WMQ_CLIENT_RECONNECT_TIMEOUT, conn.ClientReconnectTimeout); 
            }
        //}
        SetRemConnectionProperties(connectionFactory, conn, logger);
    }

    static private void SetRemConnectionProperties(IConnectionFactory cf, Env.ConnVariables conn, ILogger logger)
    {
        //In client mode, IBM MQ classes for JMS connects to the queue manager over TCP/IP.
        //In bindings mode, IBM MQ classes for JMS connects directly to the queue manager using the Java Native Interface (JNI).

        cf.SetIntProperty(XMSC.WMQ_CONNECTION_MODE, XMSC.WMQ_CM_CLIENT);//conn.IsManaged ? XMSC.WMQ_CM_CLIENT : XMSC.WMQ_CM_CLIENT_UNMANAGED);
        cf.SetStringProperty(XMSC.WMQ_QUEUE_MANAGER, conn.GroupManager);
        cf.SetStringProperty(XMSC.USERID, conn.Username);
        cf.SetStringProperty(XMSC.PASSWORD, conn.Password);

        logger.LogInformation($"Connection Cipher is set to {conn.CipherSpec}");
        logger.LogInformation($"Key Repository is set to {conn.KeyRepository}");

        if (conn.KeyRepository != null && conn.CipherSpec != null)
        {
            cf.SetStringProperty(XMSC.WMQ_SSL_KEY_REPOSITORY, conn.KeyRepository);
        }
        if (conn.CipherSpec != null)
        {
            cf.SetStringProperty(XMSC.WMQ_SSL_CIPHER_SPEC, conn.CipherSpec);
        }
    }

    /// <summary>
    /// A client channel definition table (CCDT) defines client connection channels and their attributes.
    /// Clients read this file to determine which queue managers to connect to.
    /// The CCDT file can be either JSON or binary format.
    /// </summary>
    //static private string CheckForCCDT(Env.ConnVariables conn, ILogger logger)
    //{
    //    logger.LogInformation("Checking for CCDT File");
    //    string ccdt = Environment.GetEnvironmentVariable(conn.CCDT);

    //    if (null != ccdt)
    //    {
    //        logger.LogInformation($"{conn.CCDT} environment variable is set to {ccdt}");
    //        logger.LogInformation($"Will be checking for {ccdt.Replace(conn.FILEPREFIX, string.Empty)}");
    //        if (File.Exists(ccdt.Replace(conn.FILEPREFIX, "")))
    //        {
    //            logger.LogInformation("CCDT file found");
    //            return ccdt;
    //        }
    //    }

    //    logger.LogInformation("No CCDT file found or specified");
    //    return null;
    //}



    //logger.LogInformation($"hostName and port is set {conn.Host} : {conn.Port}");
    //connectionFactory.SetStringProperty(XMSC.WMQ_HOST_NAME, conn.Host);
    //connectionFactory.SetIntProperty(XMSC.WMQ_PORT, conn.Port);


    //static public void SetConnectionProperties(IConnectionFactory connectionFactory, Env env, ILogger logger)
    //{
    //    Env.ConnVariables conn = env.Conn;

    //    string ccdtURL = CheckForCCDT(env.Conn, logger);
    //    if (null != ccdtURL)
    //    {
    //        logger.LogInformation("CCDT Environment setting found");
    //        connectionFactory.SetStringProperty(XMSC.WMQ_CCDTURL, ccdtURL);
    //    }
    //    else
    //    {
    //        if (env.NumberOfConnections() > 1)
    //        {
    //            logger.LogInformation($"There are {env.NumberOfConnections()} connections");
    //            connectionFactory.SetStringProperty(XMSC.WMQ_CONNECTION_NAME_LIST, env.BuildConnectionString());
    //            logger.LogInformation($"Connection string is {env.BuildConnectionString()}");
    //        }
    //        else
    //        {
    //            connectionFactory.SetStringProperty(XMSC.WMQ_HOST_NAME, conn.Host);
    //            logger.LogInformation($"hostName and port is set { conn.Host} : {conn.Port}");
    //            connectionFactory.SetIntProperty(XMSC.WMQ_PORT, conn.Port);
    //        }
    //        connectionFactory.SetStringProperty(XMSC.WMQ_CHANNEL, conn.Channel);
    //    }
    //    SetRemConnectionProperties(connectionFactory, conn, logger);
    //}
}
