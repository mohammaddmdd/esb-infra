@echo off
echo commandType: 1(Encrypt).
echo input file is: %1. 
echo output directory: %2. 
echo current directory: %CD%.
CD /d "C:\MCT"
echo new current directory: %CD%
start .\bin\MCTSimulator.exe  %1 %2 1

