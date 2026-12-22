using UnityEngine;

public class Tuning : ScriptableObject
{
    public float speed = 6, jump = 10, gravity = 24, buffer = .12f, grace = .09f, deadZone = .18f;
    public float tension = 8, warning = 10, radius = 12, abrasion = 6, recovery = 15;
    public float[] cooldown = { .5f, 1.2f, 2, 4 };
}
