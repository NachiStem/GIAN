from PyQt6.QtCore import QSize, Qt, QRect
from PyQt6.QtWidgets import *
from PyQt6.QtGui import QFont

import sys

qapp = QApplication

class Arial:
    h1 = QFont("Arial", 30)
    h2 = QFont("Arial", 20)
    p = QFont("Arial", 10)

class MainWin(QMainWindow):
    def __init__(self, title):
        super().__init__()
        self.setWindowTitle(title)

        self.setFixedSize(QSize(400, 250))
        central = QWidget(self)
        main_layout = QVBoxLayout(central)

        h1 = QLabel()
        h1.setText("GIAN Installer/Updater Script")
        h1.setFont(Arial.h1)

        main_layout.addWidget(h1)







        bottom = QHBoxLayout()
        bottomwidget = QWidget()

        label = QLabel()
        label.setText("Provided by NachiStem")
        label.setFont(Arial.p)

        central.setLayout(main_layout)
        bottom.addWidget(label)
        bottomwidget.setLayout(bottom)
        bottomwidget.setGeometry(QRect(10, 40, 10, 10))
        main_layout.addWidget(bottomwidget)
        self.setCentralWidget(central)

app = qapp(sys.argv)

win = MainWin("GIAN Updater")
win.show()


app.exec()