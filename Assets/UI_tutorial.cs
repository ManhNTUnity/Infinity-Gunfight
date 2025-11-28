using UnityEngine;
using TMPro;

public class UI_tutorial : MonoBehaviour
{
    [Header("Tutorial Controls Display")]
    [SerializeField] private TextMeshProUGUI moveText;
    [SerializeField] private TextMeshProUGUI wasdText;
    [SerializeField] private TextMeshProUGUI attackText;
    [SerializeField] private TextMeshProUGUI dashText;
    [SerializeField] private TextMeshProUGUI throwBombText;
    [SerializeField] private TextMeshProUGUI reloadBulletText;


    private Color highlightColor = new Color(1f, 0.227f, 0f); // #FF3A00
    private Color normalColor = Color.white;

    private InputSystem_Actions tutorialInput;

    protected void Awake()
    {
        

        tutorialInput = new InputSystem_Actions();
        tutorialInput.Enable();
    }

    private void Update()
    {
        

        // Kiểm tra và highlight text khi nhấn phím
        CheckAndHighlightControls();
    }

    private void CheckAndHighlightControls()
    {
        // Move (WASD)
        if (tutorialInput.Player.Move.IsPressed())
        {
            SetTextColor(moveText, highlightColor);
            SetTextColor(wasdText, highlightColor);
        }
        else
        {
            SetTextColor(moveText, normalColor);
            SetTextColor(wasdText, normalColor);
        }

        // Attack (Left Mouse Button)
        if (tutorialInput.Player.Attack.IsPressed())
        {
            SetTextColor(attackText, highlightColor);
        }
        else
        {
            SetTextColor(attackText, normalColor);
        }

        // Dash (Space)
        if (tutorialInput.Player.Dash.IsPressed())
        {
            SetTextColor(dashText, highlightColor);
        }
        else
        {
            SetTextColor(dashText, normalColor);
        }

        // ThrowBomb (Left Shift)
        if (tutorialInput.Player.ThrowBomb.IsPressed())
        {
            SetTextColor(throwBombText, highlightColor);
        }
        else
        {
            SetTextColor(throwBombText, normalColor);
        }

        // ReloadBullet (R Key)
        if (tutorialInput.Player.ReloadBullet.IsPressed())
        {
            SetTextColor(reloadBulletText, highlightColor);
        }
        else
        {
            SetTextColor(reloadBulletText, normalColor);
        }
    }

    private void SetTextColor(TextMeshProUGUI textComponent, Color color)
    {
        if (textComponent != null)
        {
            textComponent.color = color;
        }
    }

    private void OnDisable()
    {
        if (tutorialInput != null)
        {
            tutorialInput.Disable();
        }
    }
}
