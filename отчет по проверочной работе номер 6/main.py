import random

#функция создания массива
array = []
def create_of_array():
    for _ in range(10):
        array.append(random.randint(0, 50000))
create_of_array()
print(array)

#функция сортировки
#метод сорт
def mehtod_sort():
    arr = array
    arr = sorted(array)
    list.sort(arr)
    print(arr)
    print(array)
mehtod_sort()
#метод пузырьковой сортировки
def bubble_Sort():
   #длинна массива
   n = len(array)
   for i in range(n):
       swapped = False
       #если флажок swapped false
       # 
       # то продолжаем сравнивать индексы чисел и их сортировать
       # и когда флажок становится true 
       # то у нас сортировка остонавливается
       # #
       for z in range(n - 1 - i):
           #сравниваем элементы массива по числам
           #а флаг swapped проверяет было ли обмены
           #в данном проходе.
            if array[z] > array[z+1]: #если у нас левое больше правого то непоярдок
               array[z], array[z+1] = array[z+1], array[z] #меняем местами кортежный swap
               swapped = True #запомнили обмен был
            if not swapped:   #если обмена не было то у нас список отсортирован
                break         #завершение
print(array)
bubble_Sort()
#фунеция сортировки вставкой


     
