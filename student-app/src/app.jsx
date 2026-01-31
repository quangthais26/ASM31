import { useEffect, useState } from "react";
import "./App.css";
import {
    getStudents, createStudent, updateStudent, deleteStudent,
    getCourses, createCourse, updateCourse, deleteCourse,
    getEnrollments, createEnrollment, deleteEnrollment
} from "./api";

export default function App() {
    /* ================= STATE ================= */
    const [students, setStudents] = useState([]);
    const [courses, setCourses] = useState([]);
    const [enrollments, setEnrollments] = useState([]);
    const [studentEmail, setStudentEmail] = useState("");

    const [studentName, setStudentName] = useState("");
    const [editStudentId, setEditStudentId] = useState(null);

    const [courseName, setCourseName] = useState("");
    const [editCourseId, setEditCourseId] = useState(null);

    const [studentId, setStudentId] = useState("");
    const [courseId, setCourseId] = useState("");

    /* ================= LOAD DATA ================= */
    const loadAll = async () => {
        setStudents(await getStudents());
        setCourses(await getCourses());
        setEnrollments(await getEnrollments());
    };

    useEffect(() => { loadAll(); }, []);

    /* ================= STUDENT ================= */
    const saveStudent = async () => {
    if (!studentName || !studentEmail) {
        alert("Name & Email are required");
        return;
    }

    if (editStudentId) {
        await updateStudent(editStudentId, {
            Name: studentName,
            Email: studentEmail
        });
        setEditStudentId(null);
    } else {
        await createStudent({
            Name: studentName,
            Email: studentEmail
        });
    }

    setStudentName("");
    setStudentEmail("");
    loadAll();
};


    /* ================= COURSE ================= */
    const saveCourse = async () => {
        if (!courseName) return;

        const data = { Name: courseName };

        if (editCourseId) {
            await updateCourse(editCourseId, data);
            setEditCourseId(null);
        } else {
            await createCourse(data);
        }

        setCourseName("");
        loadAll();
    };

    /* ================= ENROLLMENT ================= */
    const saveEnrollment = async () => {
        if (!studentId || !courseId) return;

        await createEnrollment({
            StudentId: studentId,
            CourseId: courseId
        });

        setStudentId("");
        setCourseId("");
        loadAll();
    };

    return (
        <div className="app">
            <h1 className="title">🎓 Student Management System</h1>

            <div className="grid">

                {/* ================= STUDENTS ================= */}
                <div className="card">
                    <h2>👨‍🎓 Students</h2>

                    <input
                        placeholder="Student name"
                        value={studentName}
                        onChange={e => setStudentName(e.target.value)}
                    />
                    <input
    placeholder="Student email"
    value={studentEmail}
    onChange={e => setStudentEmail(e.target.value)}
/>


                    <button className="btn blue" onClick={saveStudent}>
                        {editStudentId ? "Update Student" : "Add Student"}
                    </button>

                    <ul>
                        {students.map(s => (
                            <li key={s.Id}>
                                <span>{s.Name}</span>
                                <div>
                                    <button
    onClick={() => {
        setStudentName(s.Name);
        setStudentEmail(s.Email);
        setEditStudentId(s.Id);
    }}
>
✏️
</button>


                                    <button
                                        onClick={async () => {
                                            if (window.confirm("Delete this student?")) {
                                                await deleteStudent(s.Id);
                                                loadAll();
                                            }
                                        }}
                                    >❌</button>
                                </div>
                            </li>
                        ))}
                    </ul>
                </div>

                {/* ================= COURSES ================= */}
                <div className="card">
                    <h2>📘 Courses</h2>

                    <input
                        placeholder="Course name"
                        value={courseName}
                        onChange={e => setCourseName(e.target.value)}
                    />

                    <button className="btn green" onClick={saveCourse}>
                        {editCourseId ? "Update Course" : "Add Course"}
                    </button>

                    <ul>
                        {courses.map(c => (
                            <li key={c.Id}>
                                <span>{c.Name}</span>
                                <div>
                                    <button
                                        onClick={() => {
                                            setCourseName(c.Name);
                                            setEditCourseId(c.Id);
                                        }}
                                    >✏️</button>

                                    <button
                                        onClick={async () => {
                                            if (window.confirm("Delete this course?")) {
                                                await deleteCourse(c.Id);
                                                loadAll();
                                            }
                                        }}
                                    >❌</button>
                                </div>
                            </li>
                        ))}
                    </ul>
                </div>

                {/* ================= ENROLLMENTS ================= */}
                <div className="card">
    <h2>🧾 Enrollments</h2>

    <select
        value={studentId}
        onChange={e => setStudentId(Number(e.target.value))}
    >
        <option value="">Select student</option>
        {students.map(s => (
            <option key={s.Id} value={s.Id}>
                {s.Name}
            </option>
        ))}
    </select>

    <select
        value={courseId}
        onChange={e => setCourseId(Number(e.target.value))}
    >
        <option value="">Select course</option>
        {courses.map(c => (
            <option key={c.Id} value={c.Id}>
                {c.Name}
            </option>
        ))}
    </select>

    <button className="btn purple" onClick={saveEnrollment}>
        Enroll
    </button>

    <ul>
        {enrollments.map(e => (
            <li key={e.Id}>
                <span>{e.StudentName} → {e.CourseName}</span>
                <button
                    onClick={async () => {
                        if (window.confirm("Delete this enrollment?")) {
                            await deleteEnrollment(e.Id);
                            loadAll();
                        }
                    }}
                >
                    ❌
                </button>
            </li>
        ))}
    </ul>
</div>


            </div>
        </div>
    );
}
