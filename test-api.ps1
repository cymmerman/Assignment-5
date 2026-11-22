$base = "http://localhost:5054"
$dir = Join-Path $env:TEMP "courseapi-test"
New-Item -ItemType Directory -Force -Path $dir | Out-Null

Set-Content "$dir\new.json" '{"code":"CMPS370","title":"Software Engineering","credits":3,"instructor":"Professor Reed","department":"Computer Science"}'
Set-Content "$dir\upd.json" '{"code":"CMPS370","title":"Software Engineering II","credits":4,"instructor":"Professor Reed","department":"Computer Science"}'
Set-Content "$dir\bad.json" '{"code":" ","title":"Bad","credits":9,"instructor":"X","department":""}'

function Step($title, [string[]]$curlArgs) {
    Write-Host "`n=== $title ===" -ForegroundColor Cyan
    & curl.exe -s -i @curlArgs
    Write-Host ""
}

Step "1. GET all" @("$base/api/courses")
Step "2. POST create" @("-X", "POST", "$base/api/courses", "-H", "Content-Type: application/json", "--data-binary", "@$dir\new.json")
Step "3. PUT update" @("-X", "PUT", "$base/api/courses/7", "-H", "Content-Type: application/json", "--data-binary", "@$dir\upd.json")
Step "4. GET filter by department" @("$base/api/courses/department/computer%20science")
Step "5. Invalid POST" @("-X", "POST", "$base/api/courses", "-H", "Content-Type: application/json", "--data-binary", "@$dir\bad.json")
Step "6. DELETE" @("-X", "DELETE", "$base/api/courses/7")
Step "7. GET deleted id" @("$base/api/courses/7")
