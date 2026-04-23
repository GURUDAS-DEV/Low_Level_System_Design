class MacButton : IButton
{
    public void Render() => Console.WriteLine("Rendering Mac button");
}

class MacTextBox : ITextBox
{
    public void Render() => Console.WriteLine("Rendering Mac text box");
}

class MacFactory : IGUIFactory
{
    public IButton CreateButton() => new MacButton();
    public ITextBox CreateTextBox() => new MacTextBox();
}
