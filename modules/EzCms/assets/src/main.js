// Import bộ cài đặt cơ bản (đã bao gồm đánh số dòng, tự động đóng ngoặc, tìm kiếm...)
import { basicEditor } from 'prism-code-editor/setups';

// Import các ngôn ngữ lập trình
// import 'prism-code-editor/prism/languages/javascript';
// import 'prism-code-editor/prism/languages/html';
// import 'prism-code-editor/prism/languages/css';

// Đưa hàm khởi tạo ra biến toàn cục (window) để gọi được ở file HTML bên ngoài
window.createCodeEditor = basicEditor;
