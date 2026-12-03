using System.Collections.Generic;
using UnityEngine;

// Tauler del buscamines: sé quines tombes són veïnes i quantes maleïdes té cadascuna. No decideixo res de la partida
public class GravestonesBoard : MonoBehaviour
{
    private int _total; //Número de tombes
    private int _columns; //Columnes

    // GravestonesLogic em diu quantes tombes hi ha i quantes n'hi ha a cada fila
    public void Setup(int total, int columns)
    {
        _total = total;
        _columns = columns;

        //Si no es parell aviso
        if (_total % _columns != 0)
        {
            Debug.LogError("Nombre de tombes imparell");
        }
    }

    // Retorno les posicions de les tombes que envolten una tomba
    public List<int> GetNeighbours(int index)
    {
        //Calculo les files del tauler
        int rows = _total / _columns;

        int row = index / _columns;
        int col = index % _columns;

        //Llista de veïns
        List<int> neighbours = new List<int>();

        //Recorro fila de dalt, la mateixa i la de baix
        for (int r = row - 1; r <= row + 1; r++)
        {
            //El mateix amb les columnes
            for (int c = col - 1; c <= col + 1; c++)
            {
                bool isSelf = r == row && c == col;
                bool isInside = r >= 0 && r < rows && c >= 0 && c < _columns;
                if (!isSelf && isInside)
                {
                    neighbours.Add(r * _columns + c);
                }
            }
        }
        return neighbours;
    }

    // Per a cada tomba compto quantes maleïdes té al voltant
    public int[] CountCursedNeighbours(bool[] cursed)
    {
        //Array per guardar el número de cada tomba
        int[] numbers = new int[_total];

        //Recorro les tombes
        for (int i = 0; i < _total; i++)
        {
            foreach (int n in GetNeighbours(i))
            {   
                //Si la veina és maleïda
                if (cursed[n])
                {
                    //Sumo 1 al num de la tomba
                    numbers[i]++;
                }
            }
        }

        return numbers;
    }

    // Trio a l'atzar quines tombes són maleïdes, sense tocar la primera tomba ni les seves veïnes
    public bool[] RandomCursed(int firstIndex, int cursedCount)
    {
        //Marco que les veïnes de la primera tomba no poden ser maleïdes
        List<int> forbidden = GetNeighbours(firstIndex);
        forbidden.Add(firstIndex);

        //Llista de tombes que poden ser maleïdes
        List<int> candidates = new List<int>();
        for (int i = 0; i < _total; i++)
        {
            //Si no está prohibida, la puc posar a la llista de candidates
            if (!forbidden.Contains(i))
            {
                candidates.Add(i);
            }
        }

        //Array de tombes maleïdes --> true = maleïda
        bool[] cursed = new bool[_total];
       
        //Bucle de 3 tombes maleïdes
        for (int i = 0; i < cursedCount; i++)
        {
            //Triar una tomba aleatòria de la llista de candidates
            int pick = Random.Range(0, candidates.Count);
            cursed[candidates[pick]] = true;
            // Treure-la de la llista de candidates
            candidates.RemoveAt(pick);
        }
        //Retorno les maleïdes
        return cursed;
    }
}
