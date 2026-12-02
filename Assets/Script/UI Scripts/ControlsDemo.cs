using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class ControlsDemo : MonoBehaviour
{
    [Header("Demo hero (UI Image)")]
    [SerializeField] private RectTransform hero;
    [SerializeField] private UISpriteAnimator heroAnimator;
    [SerializeField] private float moveDistance = 260f;
    [SerializeField] private float moveTime = 1.0f;
    [SerializeField] private float jumpHeight = 140f;
    [SerializeField] private float jumpTime = 0.7f;

    [Header("Key caps")]
    [SerializeField] private KeyCap keyA;
    [SerializeField] private KeyCap keyD;
    [SerializeField] private KeyCap keySpace;
    [SerializeField] private KeyCap keyE;

    [Header("Caption under the demo")]
    [SerializeField] private TMP_Text caption;

    private Sequence loop;
    private Vector2 heroStart;
    private bool initialised;

    private void Awake()
    {
        heroStart = hero.anchoredPosition;
        initialised = true;
    }

    private void OnEnable()
    {
        if (!initialised) return;
        BuildLoop();
    }

    private void OnDisable()
    {
        loop?.Kill();
        hero.DOKill();
        hero.anchoredPosition = heroStart;
    }

    private void Update()
    {
        Keyboard kb = Keyboard.current;
        if (kb == null) return;

        if (keyA != null) keyA.SetPlayerHeld(kb.aKey.isPressed);
        if (keyD != null) keyD.SetPlayerHeld(kb.dKey.isPressed);
        if (keySpace != null) keySpace.SetPlayerHeld(kb.spaceKey.isPressed);
        if (keyE != null) keyE.SetPlayerHeld(kb.eKey.isPressed);
    }

    private void BuildLoop()
    {
        loop?.Kill();
        hero.anchoredPosition = heroStart;

        loop = DOTween.Sequence().SetUpdate(true).SetLink(gameObject).SetLoops(-1);

        loop.AppendCallback(() => Step("Hold <b>D</b> to move right", keyD, true, UISpriteAnimator.State.Run, true));
        loop.Append(hero.DOAnchorPosX(heroStart.x + moveDistance, moveTime).SetEase(Ease.Linear));
        loop.AppendCallback(() => Release(keyD));

        loop.AppendCallback(() => Step("Hold <b>A</b> to move left", keyA, true, UISpriteAnimator.State.Run, false));
        loop.Append(hero.DOAnchorPosX(heroStart.x, moveTime).SetEase(Ease.Linear));
        loop.AppendCallback(() => Release(keyA));

        loop.AppendCallback(() => { Step("Press <b>SPACE</b> to jump", keySpace, false, UISpriteAnimator.State.Jump, true); if (keySpace != null) keySpace.Tap(); });
        loop.Append(hero.DOJumpAnchorPos(heroStart, jumpHeight, 1, jumpTime));
        loop.AppendCallback(() => heroAnimator.SetState(UISpriteAnimator.State.Idle));
        loop.AppendInterval(0.4f);

        loop.AppendCallback(() => { Step("Press <b>E</b> to interact", keyE, false, UISpriteAnimator.State.Idle, true); if (keyE != null) keyE.Tap(0.4f); });
        loop.AppendInterval(1.4f);
    }

    private void Step(string text, KeyCap key, bool hold, UISpriteAnimator.State state, bool faceRight)
    {
        if (caption != null)
        {
            caption.text = text;
            caption.transform.DOKill();
            caption.transform.localScale = Vector3.one * 0.9f;
            caption.transform.DOScale(1f, 0.2f).SetEase(Ease.OutBack).SetUpdate(true).SetLink(caption.gameObject);
        }

        if (hold && key != null) key.SetDemoHeld(true);
        heroAnimator.SetState(state);
        heroAnimator.Face(faceRight);
    }

    private void Release(KeyCap key)
    {
        if (key != null) key.SetDemoHeld(false);
        heroAnimator.SetState(UISpriteAnimator.State.Idle);
    }
}
