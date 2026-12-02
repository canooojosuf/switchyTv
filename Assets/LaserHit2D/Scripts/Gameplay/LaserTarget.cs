using UnityEngine;
using LaserHit2D;

namespace LaserHit2D
{
    public class LaserTarget : MonoBehaviour
    {
        [Header("Número de láser que acepta este objetivo (0 = cualquiera)")]
        [SerializeField] private int m_RequiredLaserNumber = 0;

        public bool EstaSiendoGolpeado { get; private set; }
        public bool IsHit => EstaSiendoGolpeado;
        private float ultimoTiempoGolpe = -1f;

        public void Hit(int laserNumber)
        {
            // Si m_RequiredLaserNumber > 0, verifica que coincida el color/número del láser
            if (m_RequiredLaserNumber > 0 && laserNumber != m_RequiredLaserNumber)
            {
                return;
            }

            EstaSiendoGolpeado = true;
            ultimoTiempoGolpe = Time.time;
        }

        void LateUpdate()
        {
            // Si en este frame dejó de recibir el rayo (por ejemplo giraste un espejo), vuelve a false
            if (Time.time - ultimoTiempoGolpe > 0.05f)
            {
                EstaSiendoGolpeado = false;
            }
        }
    }
}