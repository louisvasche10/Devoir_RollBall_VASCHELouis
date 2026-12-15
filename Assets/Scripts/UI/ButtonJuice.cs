using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Petite animation des boutons : grossit au survol, s'enfonce au clic.
// Les changements de sprite (survol / appuyé / désactivé) sont faits par la transition Sprite Swap du Button.
[RequireComponent(typeof(Button))]
public class ButtonJuice : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private float hoverScale = 1.05f;
    [SerializeField] private float pressScale = 0.95f;
    [SerializeField] private float speed = 18f;

    private Button button;
    private bool hovered;
    private bool pressed;
    private float target = 1f;

    private void Awake()
    {
        button = GetComponent<Button>();
    }

    private void OnDisable()
    {
        hovered = pressed = false;
        target = 1f;
        transform.localScale = Vector3.one;
    }

    public void OnPointerEnter(PointerEventData e) { hovered = true; Refresh(); }
    public void OnPointerExit(PointerEventData e) { hovered = false; pressed = false; Refresh(); }
    public void OnPointerDown(PointerEventData e) { pressed = true; Refresh(); }
    public void OnPointerUp(PointerEventData e) { pressed = false; Refresh(); }

    private void Refresh()
    {
        target = !button.IsInteractable() ? 1f : pressed ? pressScale : hovered ? hoverScale : 1f;
    }

    private void Update()
    {
        // Temps non mis à l'échelle : marche aussi quand le jeu est en pause (écran de fin).
        float s = Mathf.Lerp(transform.localScale.x, target, 1f - Mathf.Exp(-speed * Time.unscaledDeltaTime));
        transform.localScale = new Vector3(s, s, 1f);
    }
}
