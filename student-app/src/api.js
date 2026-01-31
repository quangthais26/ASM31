const BASE_URL = "http://localhost:7071/api";

/* ================= STUDENTS ================= */
export const getStudents = async () => {
    const res = await fetch(`${BASE_URL}/students`);
    return res.json();
};

export const createStudent = async (student) => {
    await fetch(`${BASE_URL}/students`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(student)
    });
};

export const updateStudent = async (id, student) => {
    await fetch(`${BASE_URL}/students/${id}`, {
        method: "PUT",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(student)
    });
};

export const deleteStudent = async (id) => {
    await fetch(`${BASE_URL}/students/${id}`, { method: "DELETE" });
};

/* ================= COURSES ================= */
export const getCourses = async () => {
    const res = await fetch(`${BASE_URL}/courses`);
    return res.json();
};

export const createCourse = async (course) => {
    await fetch(`${BASE_URL}/courses`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(course)
    });
};

export const updateCourse = async (id, course) => {
    await fetch(`${BASE_URL}/courses/${id}`, {
        method: "PUT",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(course)
    });
};

export const deleteCourse = async (id) => {
    await fetch(`${BASE_URL}/courses/${id}`, { method: "DELETE" });
};

/* ================= ENROLLMENTS ================= */
export const getEnrollments = async () => {
    const res = await fetch(`${BASE_URL}/enrollments`);
    return res.json();
};

export const createEnrollment = async (data) => {
    await fetch(`${BASE_URL}/enrollments`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(data)
    });
};

export const deleteEnrollment = async (id) => {
    await fetch(`${BASE_URL}/enrollments/${id}`, { method: "DELETE" });
};
