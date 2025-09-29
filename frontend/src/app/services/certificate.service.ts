import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Certificate, GenerateCertificate } from '../models/certificate.model';

@Injectable({
  providedIn: 'root'
})
export class CertificateService {
  private apiUrl = 'http://localhost:5000/api';

  constructor(private http: HttpClient) { }

  getMyCertificates(): Observable<Certificate[]> {
    return this.http.get<Certificate[]>(`${this.apiUrl}/certificates/my-certificates`);
  }

  getCertificateById(id: number): Observable<Certificate> {
    return this.http.get<Certificate>(`${this.apiUrl}/certificates/${id}`);
  }

  downloadCertificate(id: number): Observable<Blob> {
    return this.http.get(`${this.apiUrl}/certificates/${id}/download`, {
      responseType: 'blob'
    });
  }

  generateCertificate(certificate: GenerateCertificate): Observable<Certificate> {
    return this.http.post<Certificate>(`${this.apiUrl}/certificates/generate`, certificate);
  }

  deleteCertificate(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/certificates/${id}`);
  }
}
