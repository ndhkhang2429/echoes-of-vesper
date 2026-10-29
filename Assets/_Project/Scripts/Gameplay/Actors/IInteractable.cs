namespace EchoGame.Gameplay.Actors
{
    /// <summary>
    /// Something Wren or an echo can use with the interact button (lever; ARC terminal later).
    /// Lives in Actors so CharacterInteractor does not depend on the Puzzle folder.
    /// </summary>
    public interface IInteractable
    {
        /// <summary>
        /// Called on the tick the interact command runs while the character overlaps this object.
        /// Things only Wren may use (e.g. terminals) can ignore echoes by checking the interactor's layer.
        /// </summary>
        void Interact(CharacterInteractor interactor);
    }
}
