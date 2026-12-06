namespace NightVoyage
{
    public interface IPointerTarget
    {
        void OnPointerEnter();
        void OnPointerStay(float deltaTime, bool pressed);
        void OnPointerExit();
        void OnPointerClick();
    }
}
