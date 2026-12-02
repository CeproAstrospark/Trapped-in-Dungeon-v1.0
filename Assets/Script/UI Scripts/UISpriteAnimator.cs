using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class UISpriteAnimator : MonoBehaviour
{
    public enum State { Idle, Run, Jump }

    [SerializeField] private Sprite[] idleFrames;
    [SerializeField] private Sprite[] runFrames;
    [SerializeField] private Sprite[] jumpFrames;
    [SerializeField] private float framesPerSecond = 12f;

    private Image image;
    private State state = State.Idle;
    private float time;

    private void Awake()
    {
        image = GetComponent<Image>();
    }

    private void Update()
    {
        Sprite[] frames = state == State.Run ? runFrames : state == State.Jump ? jumpFrames : idleFrames;
        if (frames == null || frames.Length == 0) return;

        time += Time.unscaledDeltaTime;
        int frame = Mathf.FloorToInt(time * framesPerSecond);

        frame = state == State.Jump ? Mathf.Min(frame, frames.Length - 1) : frame % frames.Length;
        image.sprite = frames[frame];
    }

    public void SetState(State newState)
    {
        if (newState == state) return;
        state = newState;
        time = 0f;
    }

    public void Face(bool right)
    {
        Vector3 s = transform.localScale;
        s.x = Mathf.Abs(s.x) * (right ? 1f : -1f);
        transform.localScale = s;
    }
}
