import PyInstaller.__main__
import os
proj = os.path.dirname(__file__)

PyInstaller.__main__.run([
    os.path.join(proj, "main.py"),
    '--onefile',
    '--windowed',
    '--icon=updaterscript/src/Icon.ico',
    '--add-data=updaterscript/src/Icon.ico;.'
])