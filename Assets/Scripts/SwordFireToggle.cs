using UnityEngine;

public class SwordFireToggle : MonoBehaviour
{
    [SerializeField] private ParticleSystem fireAura;
    [SerializeField] private ParticleSystem fireBurst;

    private bool isOn = true;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            isOn = !isOn;

            if (isOn)
            {
                if (fireAura != null)
                    fireAura.Play();

                if (fireBurst != null)
                    fireBurst.Play();
            }
            else
            {
                if (fireAura != null)
                    fireAura.Stop();

                if (fireBurst != null)
                    fireBurst.Play();
            }
        }
    }
}
