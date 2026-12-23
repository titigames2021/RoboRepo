using UnityEngine;

public class ShootingSystem : MonoBehaviour
{
    GameObject[] BasicBullets;
    [SerializeField] Transform recamara;
    [SerializeField] Transform firePoint;
    [SerializeField] GameObject bulletPrefab; 
    [SerializeField] int bulletCount = 100;
    void Start()
    {// Primero creamos 100 balas y las colocamos en la recamara, estas serán las balas basicas que usarán tanto enemigos como jugador
        BasicBullets = new GameObject[bulletCount];

        for (int i = 0; i < bulletCount; i++)
        {
            BasicBullets[i] = Instantiate(bulletPrefab,recamara);
            BasicBullets[i].SetActive(false);
        }
    }

  //Metodo para activar y no instanciar la bala porque consume menos recursos , mejor instanciarlo una vez cuando carga el nivel y durnate la partida activamos y desactivamos 
    public void ShootOneBasicBullet()
    {
        for(int i=0; i < BasicBullets.Length; i++)
        {
            if (!BasicBullets[i].activeInHierarchy)
            {
                BasicBullets[i].SetActive(true);
                BasicBullets[i].transform.position = firePoint.position;
                break;
            }


        }
    }

    //OJITO HAZ BIEN Y TESTEA BIEN EL COMO SE DESACTIVAN Y SE VUELVEN ACTIVAR Y LAS COLISIONES QUE SUELEN DAR PROBLEMAS 
}
