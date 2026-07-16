class Employee {
  final int id;
  final String employeeCode;
  final String fullName;
  final String departmentName;
  final String positionName;
  final String shiftName;
  final String status;
  Employee({
    required this.id,
    required this.employeeCode,
    required this.fullName,
    required this.departmentName,
    required this.positionName,
    required this.shiftName,
    required this.status,
  });
  factory Employee.fromJson(Map<String, dynamic> json) => Employee(
    id: json['id'],
    employeeCode: json['employeeCode'],
    fullName: json['fullName'],
    departmentName: json['departmentName'],
    positionName: json['positionName'],
    shiftName: json['shiftName'],
    status: json['status'],
  );
}
