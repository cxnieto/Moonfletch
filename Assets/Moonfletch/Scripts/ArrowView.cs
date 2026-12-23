using Moonfletch.Core;
using UnityEngine;

/// Draws one arrow, in the air or stuck in something.
public class ArrowView : MonoBehaviour
{
    [SerializeField] TrailRenderer trail;
    [SerializeField] Transform model;

    Flight flight;
    Transform host;
    float quiver;

    public void Follow(Flight f) { flight = f; Place(); trail.Clear(); }

    void Place()
    {
        var p = flight.at;
        transform.position = new Vector3(p.x, p.y, p.z);
        var v = new Vector3(flight.speed.x, flight.speed.y, flight.speed.z);
        if (v.sqrMagnitude > 0.01f) transform.rotation = Quaternion.LookRotation(v);
        // further away it is drawn a little bigger, or nobody would see it
        model.localScale = Vector3.one * (1f + Mathf.Clamp(p.z, 0f, 60f) * 0.045f);
    }

    public void Stick(Transform to)
    {
        Place();
        flight = null;
        quiver = 1f;
        trail.emitting = false;
        host = to;
        if (host) transform.SetParent(host, true);
    }

    void Update()
    {
        if (flight != null) { Place(); return; }
        if (quiver <= 0f) return;
        quiver = Mathf.MoveTowards(quiver, 0f, Time.deltaTime * 1.6f);
        model.localRotation = Quaternion.Euler(Mathf.Sin(Time.time * 60f) * quiver * quiver * 5f, 0f, 0f);
    }
}
