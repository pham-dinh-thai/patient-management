dotnet publish src/QuanLyBenhNhan.csproj -c Release -r win-x64 --self-contained true -o publish
WINEDEBUG=-all wine publish/QuanLyBenhNhan.exe

dotnet publish Tests/Tests.csproj -c Release -r win-x64 --self-contained true -o publish-tests
WINEDEBUG=-all wine publish-tests/Tests.exe