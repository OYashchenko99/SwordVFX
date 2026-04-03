using UnityEngine;

public class SwordIceToggle : MonoBehaviour
{
    [SerializeField] private ParticleSystem IceAura;
    [SerializeField] private ParticleSystem IceBurst;

    private bool isOn = true;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            isOn = !isOn;

            if (isOn)
            {
                if (IceAura != null)
                    IceAura.Play();

                if (IceBurst != null)
                    IceBurst.Play();
            }
            else
            {
                if (IceAura != null)
                    IceAura.Stop();

                if (IceBurst != null)
                    IceBurst.Play();
            }
        }
    }
}
