using Moonfletch.Core;
using UnityEngine;

/// Shows a mark where the rules say it is.
public class MarkView : MonoBehaviour
{
    [Tooltip("The part that is as big as the mark")] [SerializeField] Transform body;
    [Tooltip("Size of the model when the mark measures one")] [SerializeField] float unit = 1f;
    [SerializeField] GameObject stand, ropes;

    Mark mark;
    float shown, fall, shake;

    public void Show(Mark m, float time)
    {
        mark = m;
        body.localScale = Vector3.one * (m.r * unit);
        bool low = m.y < 3.2f && m.motion is Path.Still or Path.Side or Path.Come;
        if (stand)
        {
            stand.SetActive(low);
            stand.transform.localScale = new Vector3(1f, m.y / 1.5f, 1f);
        }
        if (ropes) ropes.SetActive(m.kind is Kind.Owl or Kind.Shield || (m.Animal ? m.y > 0.5f : !low));
        shown = m.Shown(time) && m.from <= 0f ? 1f : 0f;
        Move(time);
    }

    public Transform Body => body;
    public void Hit() => shake = 1f;

    public void Move(float time)
    {
        var p = mark.At(time);
        bool on = mark.Shown(time);
        shown = Mathf.MoveTowards(shown, on ? 1f : 0f, Time.deltaTime * (mark.down ? 9f : 4f));
        shake = Mathf.MoveTowards(shake, 0f, Time.deltaTime * 2.2f);
        var at = new Vector3(p.x, p.y, p.z);
        float turn = 0f, roll = 0f;
        if (mark.Animal)
        {
            int side = mark.Facing(time);
            body.localScale = new Vector3(side, 1f, 1f) * (mark.r * unit);
            if (mark.motion == Path.Run) roll = Mathf.Sin(time * 9f) * 3f;
            if (mark.down) { fall = Mathf.MoveTowards(fall, 1f, Time.deltaTime * 2.4f); shown = 1f; }
            // it is a board with a hinge: it drops backwards
            transform.SetPositionAndRotation(at, Quaternion.Euler(-88f * fall * fall, 0f, roll));
            transform.localScale = Vector3.one;
            gameObject.SetActive(fall < 1f || time - mark.downAt < 4f);
            if (!mark.down) transform.localScale = new Vector3(1f, Mathf.Max(0.001f, Mathf.SmoothStep(0f, 1f, shown)), 1f);
            return;
        }
        if (mark.motion == Path.Swing) roll = Mathf.Sin((time * mark.speed + mark.phase) * Mathf.PI * 2f) * 0.75f * Mathf.Rad2Deg * 0.6f;
        if (mark.kind == Kind.Balloon) roll = Mathf.Sin(time * 1.7f + mark.phase * 6f) * 5f;
        if (mark.kind == Kind.Weak) turn = time * 40f;
        transform.SetPositionAndRotation(at, Quaternion.Euler(-shake * Mathf.Sin(Time.time * 34f) * 5f, 0f, roll + turn));
        float k = Mathf.SmoothStep(0f, 1f, shown);
        transform.localScale = Vector3.one * Mathf.Max(0.001f, k);
        if (mark.down && shown <= 0f) gameObject.SetActive(false);
    }
}
