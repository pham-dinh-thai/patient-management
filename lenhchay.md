dotnet publish src/QuanLyBenhNhan.csproj -c Release -r win-x64 --self-contained true -o publish
WINEDEBUG=-all wine publish/QuanLyBenhNhan.exe