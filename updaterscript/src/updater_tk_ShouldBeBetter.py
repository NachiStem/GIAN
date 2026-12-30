import tkinter as tk
from tkinter import ttk
from PIL import Image
from helper_funcs import *

icon = os.path.join(proj_dir, "icon.ico")

remote_hyperlink_creation = ""
class HyperLink(ttk.Label):
    def __init__(self, master = None, link = None):
        super().__init__(master)

        self.font = font.Font()
        self.font.configure(size=10)
        self.link = link if link is not None else remote_hyperlink_creation
        def Enter(e):
            self.font.configure(underline=True)
        def Leave(e):
            self.font.configure(underline=False)
        def Click(e):
            webbrowser.open(self.link)
        self.bind("<Enter>", Enter)
        self.bind("<Leave>", Leave)
        self.bind("<Button-1>", Click)
        
        self.configure(cursor='hand2', foreground="#0000FF", font=self.font)

class Installer(tk.Tk):
    def __init__(self, title):
        super().__init__()
        self.size = (400, 200)
        self.geometry(f"{self.size[0]}x{self.size[1]}")
        self.resizable(False, False)
        self.title(title)

        self.next = ttk.Button(self, text="Next ->")
        self.next.configure(cursor="hand2")
        # self.next.config(bg="#1E1E1E", fg="#FFFFFF", activebackground="#0A0A0A", activeforeground="#C8C8C8")
        self.next.place(x=self.size[0] - 80, y=self.size[1] - 30)

        self.back = ttk.Button(self, text="<- Back")
        self.back.configure(cursor="hand2")
        # self.back.config(bg="#1E1E1E", fg="#FFFFFF", activebackground="#0A0A0A", activeforeground="#C8C8C8")
        self.back.place(x=self.size[0] - 160, y=self.size[1] - 30)

        label = ttk.Label(self, text="GIAN by NachiStem")
        label.configure(font=("Arial", 10))
        label.place(x=5, y=self.size[1]-25)

        self.FrameElements = []
        self.iconbitmap(icon)
        
        self.Start()

    def ClearElements(self):
        
        for i in range(len(self.FrameElements)):
            el = self.FrameElements[i]
            el.destroy()
    def AddElement(self, type: type, pack_func: str, PackArgs: dict[str, any], **args):
        el = type(self)
        el.configure(**args)
        getattr(el, pack_func)(**PackArgs)
        self.FrameElements.append(el)
    def Disable(self, Button: ttk.Button):
        Button.state(["disabled"])
        if sys.platform == "win32":
            Button.configure(cursor="no")
        elif sys.platform == "darwin":
            Button.configure(cursor="notallowed")
        else:
            Button.configure(cursor="X_cursor")
    def Enable(self, Button: ttk.Button):
        Button.state(["!disabled"])
        Button.configure(cursor="hand2")
    def BindNext(self, prev_c, c):
        self.next.configure(command=c)
        self.back.configure(command=prev_c)

    def Start(self):
        self.ClearElements()
        self.BindNext(self.Start, self.First)
        self.Disable(self.back)
        self.Enable(self.next)

        self.AddElement(ttk.Label, "pack", {"pady": 5}, text="Welcome to the Game In A Nutshelf (GIAN) installer!", font=("Arial", 20), wraplength=self.size[0])
        self.AddElement(ttk.Label, "pack", {"pady": 5}, text="We will guide you through the installation process for GIAN. It's quite simple, no need to worry.", wraplength=self.size[0])
        self.AddElement(ttk.Label, "place", {"x": self.size[0]/2, "y": self.size[1]-50}, text="Click next to continue.", wraplength=self.size[0])

    def First(self):
        self.Disable(self.back)
        self.Disable(self.next)
        
        # self.AddElement(ttk.Label, "pack", {"pady": 5}, text="Wow! You clicked next! I'm proud of you!", wraplength=self.size[0])
        def render():
            global remote_hyperlink_creation
            self.ClearElements()
            self.Enable(self.back)
            self.Enable(self.next)
            self.BindNext(self.Start, self.Second)
            assets = GetAvailableAssets()
            if assets == 404:
                self.AddElement(ttk.Label, "pack", {"pady": 5}, text="Oh no! Looks like we failed to connect! (404)", wraplength=self.size[0], font=("Arial", 20))
                self.AddElement(ttk.Label, "pack", {"pady": 5}, text="You can check your internet connection and try again, or try downloading manually on github!", wraplength=self.size[0])
                remote_hyperlink_creation = "https://github.com/NachiStem/GIAN/releases/latest"
                self.AddElement(HyperLink, "pack", {"pady": 0}, text=f"(Click here to open GitHub.com on your main internet browser)", wraplength=self.size[0])

                self.BindNext(None, self.destroy)
                self.back.destroy()
                self.next.configure(text="Exit")
                return

            self.AddElement(ttk.Label, "pack", {"pady": 5}, text="First, select which release file to install:", wraplength=self.size[0])
            self.AddElement(ttk.Label, "place", {"x": 5, "y":  self.size[1]-50}, text="1", wraplength=self.size[0])
        self.after(2, render)

    def Second(self):
        self.Enable(self.back)
        self.Disable(self.next)
        self.BindNext(self.First, None)
        self.ClearElements()
        self.AddElement(ttk.Label, "place", {"x": 5, "y":  self.size[1]-50}, text="2", wraplength=self.size[0])



if __name__ == "__main__":
    Installer("GIAN Installer").mainloop()