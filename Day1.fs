namespace Day1

module Part1 =
    open System.IO
    open System

    type KeyCount = {
        key: int
        count:int64
    } with 
        static member create() =
            {
                KeyCount.key = 0;
                KeyCount.count = 0L
            }

    type Max3 = {
        Key1: KeyCount
        Key2: KeyCount
        Key3: KeyCount
    } with 
        static member empty =
            {
                Max3.Key1 = KeyCount.create();
                Max3.Key2 = KeyCount.create();
                Max3.Key3 = KeyCount.create()
            }

    let solution file =

        let nums = 
            File.ReadAllLines(file)
            |> Array.map int

        let mx3, map =
            nums
            |> Array.fold(fun (max3, countMap) num ->
                // get the current count
                let cc = Map.tryFind num countMap |> Option.defaultValue 0L
                let newCount = cc + 1L
                // update the count
                let newCountMap = Map.add num newCount countMap

                // if this count is greater than any of the max's replace them
                let newMax3 =
                    if ((newCount > max3.Key1.count) && (num <> max3.Key2.key) && (num <> max3.Key3.key)) then
                        {max3 with Key1 = {KeyCount.key = num; KeyCount.count = newCount}}
                    elif ((newCount > max3.Key2.count) && (num <> max3.Key1.key) && (num <> max3.Key3.key)) then
                        {max3 with Key2 = {KeyCount.key = num; KeyCount.count = newCount}}
                    elif ((newCount > max3.Key3.count) && (num <> max3.Key1.key) && (num <> max3.Key2.key)) then
                        {max3 with Key3 = {KeyCount.key = num; KeyCount.count = newCount}}
                    else max3
                (newMax3, newCountMap)
            ) (Max3.empty, Map.empty)
        
        printfn "max3:%A" mx3
        mx3.Key1.key * mx3.Key2.key * mx3.Key3.key