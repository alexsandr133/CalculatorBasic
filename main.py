import random

#функция создания массива
array = []
def create_of_array():
    for _ in range(6):
        array.append(random.randint(0, 99000))
create_of_array()
print(f" вот он массив {array}")

#функция сортировки
#метод сорт
def mehtod_sort():
    arr = array.copy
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
def selection_sort(array):
    #
    # 
    # данный блок работет так:
    # сначада мы находим какой то наименьший элемент
    # далее он меняется местами  с последним элементом в списке
    # если у нас остались неотстортированные элементы то 
    # у нас все вовращается заново#
    #
    
    arr1 = array.copy #создаем переменную копируя туда массив
    n = len(array)
    swaps = 0
    comps = 0

    for i in range(n-1): #данная строка делает следующее вещи i граниац неотсортированной части 
        minimum_index = i
        for j in range(i+1, n): #ищем минимум в данной чсроке  в массиве
            comps  += 1
            if arr1[j] < arr1[minimum_index]: #если правая частьт меньше левой то  ставим индекс минимума
                minimum_index = j
        if minimum_index != i:
           arr1[j], arr1[minimum_index] = arr1[minimum_index], arr1[j]
           swaps +=1
        return arr1, comps, swaps
    
result , comps , swaps = selection_sort(array)
data = [array]
print("Исходный массив: ", data[:10], "...")
print("результат: ", result[:10], "...")
print(f"Сравнений: {comps}, обменов: {swaps}")
print("Совпадает с sorted():", result == sorted(data))

selection_sort(array)    