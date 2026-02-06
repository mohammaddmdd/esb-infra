@echo off

cd..
cd..

echo Mediator Publish starts!
echo This might take a few minutes to complete.
echo Please don't interrupt the script!
echo.
echo. 

dotnet msbuild ServiceBus.sln /t:Rebuild -p:Configuration=MediatorPublish -p:Warn=0 /clp:NoSummary;NoItemAndPropertyList;ErrorsOnly -fl -flp:logfile=..\..\Shared\BuildMeIWillPublishMediators\MediatorPublishErrors.log;verbosity=quiet;WarningLevel=0;clp:NoSummary;NoItemAndPropertyList;ErrorsOnly

echo.
echo.
echo Mediator Publish Completed!
pause;

