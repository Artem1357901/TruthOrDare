const canvas = document.getElementById("screen");
const engine = new BABYLON.Engine(canvas, true);
const scene = new BABYLON.Scene(engine);
scene.clearColor = new BABYLON.Color4(0.68, 0.86, 1, 1);
const camera = new BABYLON.ArcRotateCamera(
"camera", -Math.PI / 2, 0.95, 24,
new BABYLON.Vector3(0, 0, 0), scene);

new BABYLON.HemisphericLight(
"sun", new BABYLON.Vector3(0, 1, 0), scene);

const cube = BABYLON.MeshBuilder.CreateBox(
"cube", { size: 1 }, scene);

const orange = new BABYLON.StandardMaterial("orange", scene);
orange.diffuseColor = new BABYLON.Color3(1, 0.44, 0.12);
cube.material = orange;
cube.position.set(-6, 0.5, 0);

const platforms = [];
const green = new BABYLON.StandardMaterial("green", scene);
green.diffuseColor = new BABYLON.Color3(0.22, 0.72, 0.43);
const blue = new BABYLON.StandardMaterial("blue", scene);
blue.diffuseColor = new BABYLON.Color3(0.12, 0.55, 0.95);
function addPlatform(x, z, width, depth, top, material) {
const mesh = BABYLON.MeshBuilder.CreateBox(
"platform", { width, height: 0.6, depth }, scene);

mesh.position.set(x, top - 0.3, z);
mesh.material = material;
platforms.push({ x, z, width, depth, top });}

addPlatform(-6, 0, 3, 4, 0, green);
addPlatform(-1.7, 0, 3, 4, 0.4, green);
addPlatform(2.7, 0, 3, 4, 0.9, green);
addPlatform(6.8, 0, 3, 4, 1.4, blue);

let keys = {};
let jumpRequested = false;
window.addEventListener("keydown", (event) => {
keys[event.code] = true;
if (event.code === "Space") {
event.preventDefault();
if (!event.repeat) jumpRequested = true;}});

window.addEventListener("keyup", (event) => {
keys[event.code] = false;});

window.addEventListener("blur", () => {
keys = {};
jumpRequested = false;});

const scoreBox = document.getElementById("score");
const hint = document.getElementById("hint");
const message = document.getElementById("message");
const restart = document.getElementById("restart");
const SPEED = 4.5;
const JUMP = 6.8;
const GRAVITY = 16;
let vy = 0;
let grounded = true;
let lives = 3;
let state = "playing";

function updateHUD() {
scoreBox.textContent = "Жизни: " + lives;}

function respawn() {
cube.position.set(-6, 0.5, 0);
vy = 0;
grounded = true;
keys = {};
jumpRequested = false;}

function finish(text) {
state = "finished";
message.textContent = text;}

function resetGame() {
lives = 3;
state = "playing";
message.textContent = "";
hint.textContent = "WASD + пробел. Доберись до синей платформы.";
respawn();
updateHUD();
restart.blur();}

restart.addEventListener("click", resetGame);
resetGame();

function overPlatform(p) {
return Math.abs(cube.position.x - p.x) <= p.width / 2 &&
Math.abs(cube.position.z - p.z) <= p.depth / 2;}

function moveVertical(dt) {
if (jumpRequested && grounded) {
vy = JUMP;
grounded = false;}

jumpRequested = false;
const oldFoot = cube.position.y - 0.5;
vy -= GRAVITY * dt;
cube.position.y += vy * dt;
const newFoot = cube.position.y - 0.5;
grounded = false;
for (const p of platforms) {
if (vy <= 0 && overPlatform(p) &&
oldFoot >= p.top - 0.0001 && newFoot <= p.top) {
cube.position.y = p.top + 0.5;
vy = 0;
grounded = true;
break;}}}

engine.runRenderLoop(() => {
if (state === "playing") {
const dt = Math.min(engine.getDeltaTime() / 1000, 0.05);
const step = SPEED * dt;
if (keys["KeyA"]) cube.position.x -= step;
if (keys["KeyD"]) cube.position.x += step;
if (keys["KeyW"]) cube.position.z += step;
if (keys["KeyS"]) cube.position.z -= step;
moveVertical(dt);
if (cube.position.y < -4) {
lives -= 1;
respawn();
updateHUD();
if (lives === 0) finish("Проигрыш! Попробуй ещё раз.");}

const last = platforms[platforms.length - 1];
if (state === "playing" && grounded && overPlatform(last)) {
finish("Победа! Ты добрался до финиша!");}}

scene.render();});
window.addEventListener("resize", () => engine.resize());


