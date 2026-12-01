@echo off
cd /d "%~dp0"
if not exist .git git init
echo node_modules/>.gitignore
echo *.log>>.gitignore
echo .env>>.gitignore
git add -A
git -c user.name="Durbek Avazov" -c user.email="avazovdurbek131-pixel@users.noreply.github.com" commit -m "Deploy Minecraft Ultimate 3D" || echo Nothing new to commit
git remote remove origin 2>nul
git remote add origin https://github.com/avazovdurbek131-pixel/SUN.git
git branch -M main
git push -u origin main --force
pause
