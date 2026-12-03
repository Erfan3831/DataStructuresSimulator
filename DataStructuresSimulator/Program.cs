// See https://aka.ms/new-console-template for more information

using DataStructuresSimulator.PrintSystem;
using DataStructuresSimulator.Menus;

PrintManager printManager = new PrintManager();

MainMenu mainMenu = new MainMenu(printManager);

mainMenu.Run();

