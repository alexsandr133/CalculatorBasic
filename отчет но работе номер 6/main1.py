import random

#функция создания массива
array = []
def create_of_array():
    for _ in range(10):
        array.append(random.randint(0, 50000))
create_of_array()
print(f" вот он массив {array}")

#функция сортировки
#метод сорт
def mehtod_sort():
    arr = array
    arr = sorted(array)
    list.sort(arr)
    print(arr)
    print(f"вот отсортированный массив {arr}")
mehtod_sort()
#метод пузырьковой сортировки
def bubble_Sort():
   #длинна массива
   a = array[:]
   n = len(array)
   for i in range(n-1):
       swapped = False
       #если флажок swapped false
       # 
       # то продолжаем сравнивать индексы чисел и их сортировать
       # и когда флажок становится true 
       # то у нас сортировка остонавливается
       # #
       for z in range(n-1-i):
           #сравниваем элементы массива по числам
           #а флаг swapped проверяет было ли обмены
           #в данном проходе.
            if a[z] > a[z+1]: #если у нас левое больше правого то непоярдок
               a[z], a[z+1] = a[z+1], a[z] #меняем местами кортежный swap
               swapped = True #запомнили обмен был
               print(f"после прохода {i+1} : {a}")
            if not swapped:   #если обмена не было то у нас список отсортирован
                break         #завершение
print(array)
bubble_Sort()
#фунеция сортировки выбором
def selection_sort():
    #
    # 
    # данный блок работет так:
    # сначада мы находим какой то наименьший элемент
    # далее он меняется местами  с последним элементом в списке
    # если у нас остались неотстортированные элементы то 
    # у нас все вовращается заново#
    #
    array = [] #основной массив в который мы будем добавлять числа
    arr1 = array #создаем переменную копируя туда массив
    for i in range(0, len(arr1) -1): 
        smallest_element = a
        for a in range(a+1, len[arr1]):
            if arr1[i] < arr1[smallest_element]:
                smallest_element = a
        arr1[i], arr1[smallest_element] = arr1[smallest_element], arr1[i]
        print(f"вот ващ отсортированнй массив {arr1}")
    selection_sort()    
