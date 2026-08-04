Set-Location 'g:\Desktop\Tekwondo APP\FNSystem'
& 'C:\Program Files\dotnet\dotnet.exe' build FNSystem.csproj --no-incremental 2>&1 | Out-File -FilePath 'g:\Desktop\Tekwondo APP\build_out.txt' -Encoding utf8
