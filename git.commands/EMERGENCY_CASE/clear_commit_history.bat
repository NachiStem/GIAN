@echo off
set /p "a=Are you sure want to delete all commit history? This is emergency only, like if you put your token in it. (Y/n) "

echo %a%

if %a% == Y ( goto clearhist ) else goto end

:clearhist
cd ..\..
git checkout --orphan last_branch
git add -A
git commit -am "Cleared commit history as an emergency."
git branch -D main
git branch -m main
git push -f origin main

:end
echo "Ended"