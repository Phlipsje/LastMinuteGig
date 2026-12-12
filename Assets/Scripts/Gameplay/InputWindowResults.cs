/// <summary>
/// Outcome of a single input window: whether a button was pressed in it, which one first, and whether it was the correct one.
/// </summary>
public class InputWindowResults
{
    public ButtonID FirstButtonSelected = ButtonID.None;
    public bool CorrectButtonSelected = false;
    public bool AnyButtonSelected = false;
}
