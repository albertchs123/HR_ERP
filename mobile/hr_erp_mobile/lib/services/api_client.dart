import 'dart:convert';
import 'package:http/http.dart' as http;
import 'package:shared_preferences/shared_preferences.dart';

class ApiClient {
  static const String baseUrl = 'http://localhost:5056';
  Future<String?> _getToken() async {
    final prefs = await SharedPreferences.getInstance();
    return prefs.getString('access_token');
  }

  Future<Map<String, dynamic>> login(String username, String password) async {
    final resp = await http.post(
      Uri.parse('$baseUrl/identity/api/v1/auth/login'),
      headers: {'Content-Type': 'application/json'},
      body: jsonEncode({'username': username, 'password': password}),
    );
    final body = jsonDecode(resp.body);
    if (resp.statusCode != 200) {
      throw Exception(body['message'] ?? 'Login gagal');
    }
    return body['data'];
  }

  Future<Map<String, dynamic>> getMyProfile() async {
    final token = await _getToken();
    final resp = await http.get(
      Uri.parse('$baseUrl/employee/api/v1/employees/me'),
      headers: {'Authorization': 'Bearer $token'},
    );
    final body = jsonDecode(resp.body);
    if (resp.statusCode != 200) {
      throw Exception(body['message'] ?? 'Gagal mengambil profil');
    }
    return body['data'];
  }

  Future<List<dynamic>> getLeaveTypes() async {
    final token = await _getToken();
    final resp = await http.get(
      Uri.parse('$baseUrl/leave/api/v1/leavetypes'),
      headers: {'Authorization': 'Bearer $token'},
    );
    return jsonDecode(resp.body)['data'];
  }

  Future<List<dynamic>> getMyLeaveRequests() async {
    final token = await _getToken();
    final resp = await http.get(
      Uri.parse('$baseUrl/leave/api/v1/leaverequests/mine'),
      headers: {'Authorization': 'Bearer $token'},
    );
    return jsonDecode(resp.body)['data'];
  }

  Future<void> submitLeaveRequest(
    int leaveTypeId,
    DateTime start,
    DateTime end,
    String reason,
  ) async {
    final token = await _getToken();
    final resp = await http.post(
      Uri.parse('$baseUrl/leave/api/v1/leaverequests'),
      headers: {
        'Content-Type': 'application/json',
        'Authorization': 'Bearer $token',
      },
      body: jsonEncode({
        'leaveTypeId': leaveTypeId,
        'startDate': start.toIso8601String(),
        'endDate': end.toIso8601String(),
        'reason': reason,
      }),
    );
    final body = jsonDecode(resp.body);
    if (resp.statusCode != 200)
      throw Exception(body['message'] ?? 'Gagal mengajukan cuti');
  }

  Future<String> checkIn(double lat, double lng) async {
    final token = await _getToken();
    final resp = await http.post(
      Uri.parse('$baseUrl/attendance/api/v1/attendancelogs/checkin'),
      headers: {
        'Content-Type': 'application/json',
        'Authorization': 'Bearer $token',
      },
      body: jsonEncode({'latitude': lat, 'longitude': lng}),
    );
    final body = jsonDecode(resp.body);
    if (resp.statusCode != 200) throw Exception(body['message']);
    return body['message'];
  }

  Future<String> checkOut(double lat, double lng) async {
    final token = await _getToken();
    final resp = await http.post(
      Uri.parse('$baseUrl/attendance/api/v1/attendancelogs/checkout'),
      headers: {
        'Content-Type': 'application/json',
        'Authorization': 'Bearer $token',
      },
      body: jsonEncode({'latitude': lat, 'longitude': lng}),
    );
    final body = jsonDecode(resp.body);
    if (resp.statusCode != 200) throw Exception(body['message']);
    return body['message'];
  }
}
