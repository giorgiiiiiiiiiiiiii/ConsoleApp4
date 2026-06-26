using ConsoleApp4.Models;

Student student = new Student(
    name: "John",
    surname: "Doe",
    birthDate: new DateOnly(2000, 1, 1),
    groupId: 1
);

student.PrintStudentInfo();