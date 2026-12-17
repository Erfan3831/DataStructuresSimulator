
using DataStructuresSimulator.BrowserSystem;
using DataStructuresSimulator.PrintSystem;
using DataStructuresSimulator.Menus;

PrintManager printManager = new PrintManager();

BrowserManager browserManager = new BrowserManager();

MainMenu mainMenu = new MainMenu(
    printManager,
    browserManager
);

mainMenu.Run();
