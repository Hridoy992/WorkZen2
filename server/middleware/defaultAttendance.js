import Attendance from '../../frontend/src/models/Attendance.js';
import Employee from '../../frontend/src/models/Employee.js';
const defaultAttendance = async (req, res, next) => {

    try {
        const date = new Date().toISOString().split('T')[0];
        const existingAttendance = await Attendance.findOne({ date });

        if (!existingAttendance) {
            const employees = await Employee.find({});
            const attendance = employees.map(employee =>
                ({ date, employeeId: employee._id, staus: null }));

            await Attendance.insertMany(attendance);
        }
        next();

    } catch (error) {
        res.status(500).json({ success: false, error: error })
    }
};

export default defaultAttendance;