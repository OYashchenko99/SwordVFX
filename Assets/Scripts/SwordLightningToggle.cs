using UnityEngine;

public class SwordLightningToggle : MonoBehaviour
{
    [SerializeField] private ParticleSystem LightningAura;
    [SerializeField] private ParticleSystem LightningBurst;

    private bool isOn = true;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            isOn = !isOn;

            if (isOn)
            {
                if (LightningAura != null)
                    LightningAura.Play();

                if (LightningBurst != null)
                    LightningBurst.Play();
            }
            else
            {
                if (LightningAura != null)
                    LightningAura.Stop();

                if (LightningBurst != null)
                    LightningBurst.Play();
            }
        }
    }
}
