from helper_funcs import *

class UpdaterTk(tk.Tk):
    def __init__(self, title):
        super().__init__(className="UpdaterTk")
        self.size = (650, 300)
        self.title(title)
        self.h1 = ("Arial", 20)
        self.h2 = ("Arial", 15)
        self.bg = "#0a0a0a"
        self.config(bg=self.bg)
        self.resizable(False, False)

        ####### First Screen #######
        self.maintitle = self.Label("Welcome to Game In A Nutshelf (GIAN) Updater!", "#FFFFFF")
        self.maintitle.pack(pady=10)
        self.titleh2 = self.Label("Click proceed to proceed to installation process.", "#FFFFFF", self.h2)
        self.titleh2.pack(pady=10)
        
        self.proceed_btn = self.Button("Proceed", activebg="#151515", bg="#0f0f0f", Click=self.InstallGIANScreen)
        self.proceed_btn.place(x=self.size[0]-self.size[0]/3, y=self.size[1]/2, width=100, height=50)

        self.geometry(f"{self.size[0]}x{self.size[1]}")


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
        self.DestroyChildren()


        
        
        self.Label("Select asset: ", font=("Arial", 10)).grid(column=0, row=0, pady=10, padx=10)
        assets = GetAvailableAssets()
        keys = list(assets.keys())
        opt = tk.StringVar(value=keys[0])

        selected = [opt.get()]
        def Callback(selection):
            selected[0] = selection
            # ValidateDropdown(None)
        dropdown = tk.OptionMenu(self, opt, *keys, command=Callback)
        dropdown.grid(column=1, row=0, pady=10, padx=10)

        def ValidateDropdown(e):
            self.DestroyChildren()
            asset = selected[0]
            print(f"User chose {asset} (id: {assets[asset]})")
            self.Label(f"Downloading GIAN from github... This may take a while.", font=("Arial", 10)).pack(pady=10)
            def execute_installation():
                status = InstallGitRelease(assets[asset])
                self.DestroyChildren()
                self.Label(f"{status[0]}\nStatus code: {status[1]}", font=("Arial", 10)).pack(pady=10)
            self.after(1, execute_installation)
            
        self.Button("Next", Click=ValidateDropdown).grid(column=2, row=0, pady=10, padx=10)
        # self.Label(f"{status[0]} code {status[1]}", font=("Arial", 10)).pack()
    
    def DestroyChildren(self):
        children = list(self.children.values())
        for child in children:
            child.destroy()


if __name__ == "__main__":
    UpdaterTk("GIAN Updater").mainloop()