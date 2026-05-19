:: 安装
dotnet tool install nalan-abp
dotnet tool install -g --add-source ./nupkg nalan-abp
:: 卸载
dotnet tool uninstall -g nalan-abp
:: 使用
nalan-abp -v  [查看版本]
nalan-abp -h  [查看帮助]
nalan-abp new Acme.BookStore -csf  [创建 Acme.BookStore 项目，并创建解决方案文件夹]
