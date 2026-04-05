import multer from "multer";
import Employee from "../../frontend/src/models/Employee.js";
import User from "../../frontend/src/models/User.js";
import bcrypt from "bcrypt";
import path from "path";
import Department from "../../frontend/src/models/Department.js";

const storage = multer.diskStorage({
  destination: (req, file, cb) => {
    cb(null, "public/uploads");
  },
  filename: (req, file, cb) => {
    cb(null, Date.now() + path.extname(file.originalname));
  },
});

const upload = multer({ storage: storage });

const addEmployee = async (req, res) => {
  try {
    const {
      name,
      email,
      employeeId,
      dob,
      gender,
      maritalStatus,
      designation,
      department,
      salary,
      password,
      role,
    } = req.body;
    // basic validation
    if (!name || !email || !employeeId || !password || !department || !salary) {
      return res
        .status(400)
        .json({ success: false, error: "missing required fields" });
    }

    // prevent duplicate user/email
    const user = await User.findOne({ email });
    if (user) {
      return res
        .status(400)
        .json({ success: false, error: "user already registered" });
    }

    // ensure employeeId is unique
    const existingEmp = await Employee.findOne({ employeeId });
    if (existingEmp) {
      return res
        .status(400)
        .json({ success: false, error: "employeeId already exists" });
    }

    // ensure department exists
    const dep = await Department.findById(department);
    if (!dep) {
      return res
        .status(400)
        .json({ success: false, error: "department not found" });
    }

    const hashPassword = await bcrypt.hash(password, 10);

    const newUser = new User({
      name,
      email,
      password: hashPassword,
      role,
      profileImage: req.file ? req.file.filename : "",
    });
    const savedUser = await newUser.save();

    const newEmployee = new Employee({
      userId: savedUser._id,
      employeeId,
      dob,
      gender,
      maritalStatus,
      designation,
      department,
      salary: Number(salary),
    });

    try {
      await newEmployee.save();
      return res.status(200).json({ success: true, message: "employee created" });
    } catch (empErr) {
      // cleanup created user to avoid orphaned user documents
      try {
        await User.deleteOne({ _id: savedUser._id });
      } catch (cleanupErr) {
        console.error('Failed to cleanup user after employee creation error:', cleanupErr);
      }
      console.error('Employee save error:', empErr);
      return res
        .status(500)
        .json({ success: false, error: empErr.message || 'failed to create employee' });
    }
  } catch (error) {
    console.log(error);
    return res
      .status(500)
      .json({ success: false, error: "server error in adding employee" });
  }
};

const getEmployees = async (req, res) => {
  try {
    const employees = await Employee.find()
      .populate("userId", { password: 0 })
      .populate("department");
    return res.status(200).json({ success: true, employees });
  } catch (error) {
    return res
      .status(500)
      .json({ success: false, error: "get employees server error" });
  }
};

const getEmployee = async (req, res) => {
  const { id } = req.params;
  try {
    let employee;
    employee = await Employee.findById({ _id: id })
      .populate("userId", { password: 0 })
      .populate("department");
    if (!employee) {
      employee = await Employee.findOne({ userId: id })
        .populate("userId", { password: 0 })
        .populate("department");
    }
    return res.status(200).json({ success: true, employee });
  } catch (error) {
    return res
      .status(500)
      .json({ success: false, error: "get employees server error" });
  }
};

const updateEmployee = async (req, res) => {
  try {
    const { id } = req.params;
    const { name, maritalStatus, designation, department, salary } = req.body;

    const employee = await Employee.findById({ _id: id });
    if (!employee) {
      return res
        .status(404)
        .json({ success: false, error: "employee not found" });
    }
    const user = await User.findById({ _id: employee.userId })

    if (!user) {
      return res
        .status(404)
        .json({ success: false, error: "user not found" });
    }

    const updateUser = await User.findByIdAndUpdate({ _id: employee.userId }, { name })
    const updateEmployee = await Employee.findByIdAndUpdate({ _id: id }, {
      maritalStatus,
      designation, salary, department
    })

    if (!updateEmployee || !updateUser) {
      return res
        .status(404)
        .json({ success: false, error: "document not found" });
    }

    return res.status(200).json({ success: true, message: "employee update" })

  } catch (error) {
    return res
      .status(500)
      .json({ success: false, error: "update employees server error" });
  }
};

const fetchEmployeesByDepId = async (req, res) => {
  const { id } = req.params;
  try {
    const employees = await Employee.find({ department: id })
    return res.status(200).json({ success: true, employees });
  } catch (error) {
    return res
      .status(500)
      .json({ success: false, error: "get employeesbyDepId server error" });
  }
}

export { addEmployee, upload, getEmployees, getEmployee, updateEmployee, fetchEmployeesByDepId };
