using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AmmoText : MonoBehaviour
{
    public HitscanGun gun;
    public Text text;

    // Update is called once per frame
    void Update()
    {
        if (!gun || !text) return;

        text.text = $"{gun.ammoInMag} / {gun.magazineSize}";
    }
}
