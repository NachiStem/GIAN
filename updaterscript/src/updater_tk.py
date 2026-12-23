from helper_funcs import *

class UpdaterTk(tk.Tk):
    def __init__(self, title):
        super().__init__()
        self.size = (650, 300)
        self.geometry(f"{self.size[0]}x{self.size[1]}")
        self.title(title)
        self.h1 = font.Font(self, size=20)
        self.h2 = font.Font(self, size=15)
        self.bg = "#0a0a0a"
        self.config(bg=self.bg)
        self.resizable(False, False)

        ####### First Screen #######
        self.Label("Welcome to Game In A Nutshelf (GIAN) Updater!", "#FFFFFF").pack(pady=10)
        self.Label("How can I help?", "#FFFFFF", self.h2).pack(pady=10)

        # size = self.
        # print(size)
        
        self.Button("Install GIAN", activebg="#151515", bg="#0f0f0f", Click=self.InstallGIANScreen).place(x=self.size[0]/2-125, y=self.size[1]/2, width=100)
        self.Button("Update GIAN", activebg="#151515", bg="#0f0f0f", Click=self.UpdateGIANScreen).place(x=self.size[0]/2+25, y=self.size[1]/2, width=100)


    def Label(self, text: str = "Label Text", fg: str = "#FFFFFF", font: font.Font = None):
        return tk.Label(self, fg=fg, text=text, bg=self.bg, font=self.h1 if font is None else font)

    def Button(self, text: str = "Button Text", fg: str = "#FFFFFF", bg = None, activebg = None, activefg = "#FFFFFF", Click: callable = None):
        bg = bg if bg is not None else self.bg
        activebg = activebg if activebg is not None else self.bg
        btn = tk.Button(text=text, fg=fg, bg=bg, activebackground=activebg, activeforeground=activefg, cursor="hand2")
        def Enter(e):
            btn.config(bg=activebg, fg=activefg)
        def Leave(e):
            btn.config(bg=bg, fg=fg)

        btn.bind("<Enter>", Enter)
        btn.bind("<Leave>", Leave)
        if callable(Click):
            btn.bind("<Button-1>", Click)

        return btn

    def InstallGIANScreen(self, e):
        print("Install GIAN!!!")

    def UpdateGIANScreen(self, e):
        print("Update GIAN!!!")


if __name__ == "__main__":
    UpdaterTk("Test").mainloop()