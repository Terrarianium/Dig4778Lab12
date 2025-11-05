using System;
using UnityEngine;

class QuickSort : MonoBehaviour
{

    public int partition(int[] array, int first, int last)
    {
        int pivot = array[last];
        int smaller = (first - 1);

        for (int element = first; element < last; element++)
        {
            if (array[element] < pivot)
            {
                smaller++;

                int temporary = array[smaller];
                array[smaller] = array[element];
                array[element] = temporary;
            }
        }

        int temporaryNext = array[smaller + 1];
        array[smaller + 1] = array[last];
        array[last] = temporaryNext;

        return smaller + 1;

    }

    public void quickSort(int[] array, int first, int last)
    {
        if (first < last)
        {
            int pivot = partition(array, first, last);

            quickSort(array, first, pivot - 1);
            quickSort(array, pivot + 1, last);

        }
    }
}

class MainClass : MonoBehaviour
{
    public void Start()
    {

        QuickSort quickSortObject = new QuickSort();

        int[] array = { 1, 4, 2, 5, 3, 6};

        quickSortObject.quickSort(array, 0, array.Length - 1);

        for (int i = 0; i < array.Length; i++)
        {
            Debug.Log(array[i]);
        }
        
    }
}
