CREATE DATABASE C#project;
Use C#project;

CREATE TABLE patients(
patientid INT PRIMARY KEY,
patientname VARCHAR(100)NOT NULL,
age INT,
gender VARCHAR(100),
address VARCHAR(100),
);

CREATE TABLE Doctor(
Doctori INT PRIMARY KEY,
DoctorName VARCHAR(100)NOT NULL,
Speciality VARCHAR(100)NOT NULL,
Doctor_phone VARCHAR(100)NOT NULL,
Department VARCHAR(100),
);

CREATE TABLE Nurse(
NurseID INT PRIMARY KEY,
NurseName VARCHAR(100)NOT NULL,
Nurse_phone VARCHAR(100)NOT NULL,
Department VARCHAR(100),
);

CREATE TABLE Appointment(
AID INT PRIMARY KEY,
PatientName VARCHAR(100)NOT NULL,
DoctorName VARCHAR(100)NOT NULL,
App_date DATE,
APP_Status VARCHAR(100)NOT NULL,
);

CREATE TABLE Medical_Record(
MID INT PRIMARY KEY,
PatientName VARCHAR,
DoctorName VARCHAR,
Nurse VARCHAR,
Diagnosis VARCHAR,
Treatment VARCHAR,
Prescription VARCHAR,
);

CREATE TABLE Bill(
BID INT PRIMARY KEY,
PatientName VARCHAR,
Amount INT,
Bill_Status VARCHAR,
);