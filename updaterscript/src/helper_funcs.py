import sys
import os
import tkinter as tk
from tkinter import font
import webbrowser
import requests
from pathlib import Path
import zipfile
import io

def clear_console():
    if sys.platform == 'win32':
        os.system('cls')
    else:
        os.system('clear')

def GetProjectDir():
    if hasattr(sys, "frozen"):
        return os.path.dirname(sys.executable)
    else:
        return os.path.dirname(__file__)

proj_dir = GetProjectDir()


###### TKINTER STUFF ######
def RGB_to_HEX(r: int, g: int, b: int):
    return f"#{r:02x}{g:02x}{b:02x}"

def LinkedText(string: str):
    links = string.split("<link>")
    true_links = []
    is_first = True

    for link in links:
        if is_first:
            true_links.append(('', False, link)) # (link, is_link, display_name)
            is_first = False
            continue

        args = link.split('|')
        if len(args) != 2: # <link>display_name|link</>...
            return [('', False, string)]

        link_end = args[1].split('</>')
        display_name = args[0]
        link = link_end[0].replace(' ', '').replace('\n', '')
        true_links.append((link, True, display_name))

        if len(link_end) > 1:
            true_links.append(('', False, link_end[1]))

    return true_links



class SimpleMessageWin(tk.Tk):
    def __init__(self, Message: str, title="!!!"):
        super().__init__(className=title)
        bg = RGB_to_HEX(30, 15, 20)
        self.font_size = 15
        self.f = font.Font(size=self.font_size)
        for link in LinkedText(Message):
            if link[1]:
                self.BindLinkText(tk.Label(self, text=link[2], bg=bg), link[0]).pack()
            else:
                tk.Label(self, text=link[2], bg=bg, fg=RGB_to_HEX(200, 190, 195), font=self.f).pack(padx=50)
        self.BindButton(tk.Button(self, text="Ok", activebackground=RGB_to_HEX(100, 100, 100), activeforeground=RGB_to_HEX(255, 255, 255), command=self.destroy), FGRestColor=RGB_to_HEX(200, 190, 195), FGHovrColor=RGB_to_HEX(255, 220, 230)).pack(padx=10, pady=10)
        
        self.config(bg=bg)

        self.resizable(False, False)




    def BindButton(self, Button: tk.Button, RestColor: str = RGB_to_HEX(20, 10, 15), HovrColor: str = RGB_to_HEX(40, 20, 30), FGRestColor: str | None = None, FGHovrColor: str | None = None):
        def Enter(e = None):
            if FGHovrColor is not None:
                Button.config(bg=HovrColor, fg=FGHovrColor)
            else:
                Button.config(bg=HovrColor)
        def Leave(e = None):
            if FGRestColor is not None:
                Button.config(bg=RestColor, fg=FGRestColor)
            else:
                Button.config(bg=RestColor)
        
        Button.config(cursor="hand2", font=self.f)
        Button.bind("<Enter>", Enter)
        Button.bind("<Leave>", Leave)
        Leave()

        return Button

    def BindLinkText(self, label: tk.Label, link: str, HovrColor: str = RGB_to_HEX(255, 200, 255), RestColor: str = RGB_to_HEX(200, 150, 200)):
        f = font.Font(label, size=self.font_size)
        label.config(font=f, cursor="hand2")
        def Enter(e = None):
            label.config(fg=HovrColor)
            f.config(underline=True)
        def Leave(e = None):
            label.config(fg=RestColor)
            f.config(underline=False)
        def Click(e = None):
            webbrowser.open(link)

        label.bind("<Enter>", Enter)
        label.bind("<Leave>", Leave)
        label.bind("<Button-1>", Click)

        Leave()

        return label


token = None
def GetAvailableAssets():
    owner = "NachiStem"
    repo = "GIAN"

    headers = {
        "Accept": "application/vnd.github+json"
    }
    if token:
        headers["Authorization"] = f"Bearer {token}"

    latest = requests.get(
        f"https://api.github.com/repos/{owner}/{repo}/releases/latest",
        headers=headers,
        allow_redirects=True
    )

    if latest.status_code == 404:
        return 404

    available_assets = latest.json()["assets"]
    final = {}
    for asset in available_assets:
        final[asset["name"]] = asset["id"]

    return final

def InstallGitRelease(asset_id, installdir) -> tuple[str, int]: 
    owner = "NachiStem"
    repo = "GIAN"

    print(f"Installing {owner}/{repo}")

    headers = {
        "Accept": "application/vnd.github+json"
    }
    if token:
        headers["Authorization"] = f"Bearer {token}"

    r = requests.get(
        f"https://api.github.com/repos/{owner}/{repo}/releases/assets/{asset_id}",
        headers=headers,
        allow_redirects=True
    )

    if r.status_code == 404:
        print(r.status_code)
        return ("Asset not found", r.status_code)

    print(r.json()['browser_download_url'])

    # webbrowser.open(r.json()['browser_download_url'])

    download = requests.get(
        r.json()['browser_download_url'],
        headers=headers
    )

    try:
        download.raise_for_status()
    except Exception as e:
        print(f"{e.__class__.__name__} {download.status_code}")
        return (str(e), download.status_code)

    output = Path(installdir)
    print(f"Installing at '{output}'")
    output.mkdir(exist_ok=True)

    with zipfile.ZipFile(io.BytesIO(download.content)) as zip:
        zip.extractall(output)

    print(f"Success (Status: {download.status_code})")
    return ("Success", download.status_code)



# if __name__ == "__main__":
#     clear_console()
#     print("Wtf are you doing")
#     from updater import *