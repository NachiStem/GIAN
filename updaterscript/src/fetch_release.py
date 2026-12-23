import requests
from os import path
import os
import zipfile
import sys
import tkinter as tk
from tkinter import font
import webbrowser
import traceback

def GetProjectDir():
    if hasattr(sys, "frozen"):
        return os.path.dirname(sys.executable)
    else:
        return os.path.dirname(__file__)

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
            
    
            

class Message(tk.Tk):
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




dirpath = path.join(GetProjectDir(), "temporary_app_dir")
if not path.exists(dirpath):
    os.mkdir(dirpath)

def DownloadZip(link: str):
    r = requests.get(link)
    if r.status_code == 404:
        msg = Message(Message=f"\n<link>404. Query failed (Click to view link)|{link}</>\n\nIf the problem persists,\nyou can always download it manually on <link>GitHub|https://github.com/NachiStem/GIAN/releases</>")
        msg.mainloop()
        return r.status_code

    print(r.content)
    link_elements = link.split('/')
    zippath = path.join(dirpath, link_elements[-1])
    ###### Save the zip file ######
    if path.exists(zippath):
        with open(zippath, 'wb') as f:
            f.write(r.content)
            f.close()
    else:
        with open(zippath, 'xb') as f:
            f.write(r.content)
            f.close()

    try:
        with zipfile.ZipFile(zippath, 'r') as z:
            z.extractall(dirpath)
    except Exception as e:
        msg = Message(f"\nWhoops!\n\nLooks like we failed to extract the\nrelease zip file. You could try\nrelaunching {path.basename(sys.executable)}, or try downloading it\nand extracting it manually on <link>GitHub|https://github.com/NachiStem/GIAN/releases</>")
        btn = msg.BindButton(tk.Button(msg, text="See traceback.txt", fg="#FFFFFF"))
        try:
            str_exc = traceback.format_exc(e)
        except Exception as e2:
            str_exc = f"[UNFORMATTED] '{str(e)}'\n(traceback errored: '{e2}')"
        tbtxtpath = path.join(dirpath, "GIANTraceback_updater.txt")
        def Click(e):
            webbrowser.open(tbtxtpath)
        btn.bind("<Button-1>", Click)
        btn.pack(anchor='e')
        
        if path.exists(tbtxtpath):
            with open(tbtxtpath, 'wt') as tbf:
                tbf.write(str_exc)
                tbf.close()
        else:
            with open(tbtxtpath, 'xt') as tbf:
                tbf.write(str_exc)
                tbf.close()

    
        msg.mainloop()
        return r.status_code

    Message(f"Download and extract were both successful!\nRequest Status Code: {r.status_code}", "Success").mainloop()
    return r.status_code


DownloadZip("https://github.com/NachiStem/GIAN/releases/download/first_version/all_included_build.zip")