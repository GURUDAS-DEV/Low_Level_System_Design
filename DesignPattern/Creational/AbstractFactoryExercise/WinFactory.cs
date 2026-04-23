class WinButton : IButton
{
    public void Render() => Console.WriteLine("Rendering Windows button");
}

class WinTextBox : ITextBox
{
    public void Render() => Console.WriteLine("Rendering Windows text box");
}

class WinFactory : IGUIFactory
{
    public IButton CreateButton() => new WinButton();
    public ITextBox CreateTextBox() => new WinTextBox();
}
