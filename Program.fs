// F# 类型系统演示
// 展示 F# 中的各种类型定义和使用

module TypeDemo

// ===== 记录类型 (Record Type) =====
type Person = {
    Name: string
    Age: int
    City: string
}

// ===== 联合类型 (Discriminated Union) =====
type Shape =
    | Circle of radius: float
    | Rectangle of width: float * height: float
    | Triangle of baseLen: float * height: float

// ===== 可辨识联合 (Algebraic Data Types) =====
type Result<'T> =
    | Success of 'T
    | Failure of string

// ===== 枚举类型 =====
type Color =
    | Red = 1
    | Green = 2
    | Blue = 3

// ===== 计算形状面积的函数 =====
let getArea shape =
    match shape with
    | Circle r -> System.Math.PI * r * r
    | Rectangle (w, h) -> w * h
    | Triangle (b, h) -> 0.5 * b * h

// ===== 显示结果的函数 =====
let showPerson person =
    printfn "姓名: %s, 年龄: %d, 城市: %s"
        person.Name person.Age person.City

let showShape shape =
    match shape with
    | Circle r -> printfn "圆形: 半径 = %.2f, 面积 = %.2f" r (getArea shape)
    | Rectangle (w, h) -> printfn "矩形: 宽 = %.2f, 高 = %.2f, 面积 = %.2f" w h (getArea shape)
    | Triangle (b, h) -> printfn "三角形: 底边 = %.2f, 高 = %.2f, 面积 = %.2f" b h (getArea shape)

let showResult result =
    match result with
    | Success value -> printfn "成功: %A" value
    | Failure msg -> printfn "失败: %s" msg

// ===== 主测试函数 =====
let test () =
    printfn "=== 记录类型 ==="
    let person = { Name = "张三"; Age = 30; City = "北京" }
    showPerson person

    printfn "\n=== 联合类型 - 形状 ==="
    let circle = Circle 5.0
    let rectangle = Rectangle (4.0, 6.0)
    let triangle = Triangle (3.0, 4.0)
    showShape circle
    showShape rectangle
    showShape triangle

    printfn "\n=== 泛型联合类型 ==="
    let success: Result<int> = Success 42
    let failure: Result<int> = Failure "发生错误"
    showResult success
    showResult failure

    printfn "\n=== 枚举类型 ==="
    let color = Color.Green
    printfn "选择的颜色: %A (值: %d)" color (int color)

// 执行测试
test()
