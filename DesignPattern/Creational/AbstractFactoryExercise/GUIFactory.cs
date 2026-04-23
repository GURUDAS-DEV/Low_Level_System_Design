interface IButton
{
    void Render();
}

interface ITextBox
{
    void Render();
}

// Each factory creates one matching family of controls.
interface IGUIFactory
{
    IButton CreateButton();
    ITextBox CreateTextBox();
}
