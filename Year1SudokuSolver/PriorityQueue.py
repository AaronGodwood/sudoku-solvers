class PriorityQueue:  # priority queue

    def __init__(self):
        self.elements = []
        self.priorities = []
        self.Count = 0

    def shiftElements(self, myList, startIndex):
        temp = myList[-1]
        for i in range(len(myList) - 1, startIndex, -1):
            myList[i] = myList[i - 1]
        myList.append(temp)
        return myList

    def Dequeue(self):
        self.priorities.pop(0)
        self.Count = self.Count - 1
        return self.elements.pop(0)

    def Enqueue(self, element, priority):
        if len(self.elements) == 0:
            self.elements.append(element)
            self.priorities.append(priority)
            self.Count = self.Count + 1

        else:

            for i in range(len(self.priorities)):
                if priority <= self.priorities[i]:

                    self.priorities = self.shiftElements(self.priorities, i)
                    self.priorities[i] = priority
                    self.elements = self.shiftElements(self.elements, i)
                    self.elements[i] = element
                    self.Count = self.Count + 1
                    break

                elif i == len(self.priorities) - 1:
                    self.priorities.append(priority)
                    self.elements.append(element)
                    self.Count = self.Count + 1
                    break