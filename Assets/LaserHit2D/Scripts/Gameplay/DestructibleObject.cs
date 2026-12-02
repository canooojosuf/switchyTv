using UnityEngine;

namespace LaserHit2D
{
    public class DestructibleObject : MonoBehaviour
    {
        [SerializeField] private int m_Health = 10;
        [SerializeField] private GameObject m_DestroyEffect;
        [SerializeField] private bool m_AvanzaNivelAlDestruirse = false;

        private bool m_IsDestroyed = false;

        public void ApplyLaserDamage(float damageAmount)
        {
            if (m_IsDestroyed || m_Health <= 0) return;

            int damage = Mathf.CeilToInt(damageAmount);
            m_Health -= damage;

            if (m_Health <= 0)
            {
                m_IsDestroyed = true;

                if (m_DestroyEffect != null)
                    Instantiate(m_DestroyEffect, transform.position, Quaternion.identity);

                if (m_AvanzaNivelAlDestruirse)
                {
                    LogicaSwitch logica = FindObjectOfType<LogicaSwitch>();
                    if (logica != null)
                    {
                        logica.GanarJuego();
                    }
                }

                Destroy(gameObject);
            }
        }
    }
}