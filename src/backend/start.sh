#!/bin/bash
./end.sh
nohup dotnet Nalan.Abp.Web.dll > /dev/null 2>&1 &
echo "Nalan-启动成功!"
