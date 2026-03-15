# F# 类型系统演示

这是一个 F# 程序，展示了 F# 强大的类型系统。

## 代码说明

### 记录类型 (Record Type)
```fsharp
type Person = {
    Name: string
    Age: int
    City: string
}
```
记录类型用于表示带有命名字段的复合数据类型。

### 联合类型 (Discriminated Union)
```fsharp
type Shape =
    | Circle of radius: float
    | Rectangle of width: float * height: float
    | Triangle of base: float * height: float
```
联合类型允许一个值是多种不同形状之一。

### 泛型联合类型
```fsharp
type Result<'T> =
    | Success of 'T
    | Failure of string
```
使用泛型创建可复用的类型。

### 枚举类型
```fsharp
type Color =
    | Red = 1
    | Green = 2
    | Blue = 3
```
枚举类型定义一组命名的常量。

## 运行方式

```bash
dotnet fsi Program.fs
```

## 运行结果

```
=== 记录类型 ===
姓名: 张三, 年龄: 30, 城市: 北京

=== 联合类型 - 形状 ===
圆形: 半径 = 5.00, 面积 = 78.54
矩形: 宽 = 4.00, 高 = 6.00, 面积 = 24.00
三角形: 底 = 3.00, 高 = 4.00, 面积 = 6.00

=== 泛型联合类型 ===
成功: 42
失败: 发生错误

=== 枚举类型 ===
选择的颜色: Green (值: 2)
```

## F# 类型系统特点

- **不可变性**：默认情况下数据是不可变的
- **类型推断**：编译器自动推断类型
- **模式匹配**：强大的模式匹配功能
- **泛型支持**：支持参数化类型
- **可区分联合**：强大的代数数据类型
