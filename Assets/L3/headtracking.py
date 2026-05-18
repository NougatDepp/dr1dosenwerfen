#!/usr/bin/python
# -*- coding: latin-1 -*-

import cv2
import numpy as np
import socket

# Konfiguration für UDP
UDP_IP = "127.0.0.1"  # IP-Adresse des Empfängers
UDP_PORT = 5005       # Portnummer des Empfängers

# Erstelle ein UDP-Socket
sock = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)

# Funktion zum Senden von Daten über UDP
def send_data(data):
    sock.sendto(data.encode(), (UDP_IP, UDP_PORT))

# Laden des trainierten Gesichtserkenners
face_cascade = cv2.CascadeClassifier(cv2.data.haarcascades + 'haarcascade_frontalface_default.xml')

# Starte die Kamera
cap = cv2.VideoCapture(0)

while True:
    
    # Lies ein Bild von der Kamera
    ret, frame = cap.read()
    
    # Konvertiere das Bild in Graustufen
    gray = cv2.cvtColor(frame, cv2.COLOR_BGR2GRAY)
    
    # Erkenne Gesichter im Bild
    faces = face_cascade.detectMultiScale(gray, 1.3, 5)
    print(faces)
    # Durchlaufe erkannte Gesichter und sende ihre Positionen
    for (x,y,w,h) in faces:
        # Zeichne ein Rechteck um das erkannte Gesicht
        cv2.rectangle(frame,(x,y),(x+w,y+h),(255,0,0),2)
        
        # Berechne die Mitte des Gesichts
        face_center_x = x + w//2
        face_center_y = y + h//2
        
        # Sende die Position des Gesichts über UDP
        send_data(f"Face Position: ({face_center_x}, {face_center_y})")
        print(f"Sent Face Position: ({face_center_x}, {face_center_y})")
    
    # Zeige das Bild mit den erkannten Gesichtern
    cv2.imshow('Face Detection', frame)
    
    # Beende die Schleife, wenn 'q' gedrückt wird
    if cv2.waitKey(1) & 0xFF == ord('q'):
        break

# Stoppe die Kamera und schließe das Fenster
cap.release()
cv2.destroyAllWindows()

