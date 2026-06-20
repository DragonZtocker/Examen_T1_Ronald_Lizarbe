package com.tempus.backend.controller;

import com.tempus.backend.model.Empleado;
import com.tempus.backend.repository.EmpleadoRepository;
import jakarta.validation.Valid;
import org.springframework.http.HttpStatus;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

import java.util.List;

/**
 * Controlador REST que permite registrar y consultar la informacion
 * de los empleados de TEMPUS SAC.
 *
 * Endpoints:
 *   GET    /api/empleados        -> lista todos los empleados
 *   GET    /api/empleados/{id}   -> obtiene un empleado por id
 *   POST   /api/empleados        -> registra un nuevo empleado
 *   PUT    /api/empleados/{id}   -> actualiza un empleado
 *   DELETE /api/empleados/{id}   -> elimina un empleado
 */
@RestController
@RequestMapping("/api/empleados")
@CrossOrigin(origins = "*") // Permite el consumo desde el Frontend ReactJS
public class EmpleadoController {

    private final EmpleadoRepository repository;

    public EmpleadoController(EmpleadoRepository repository) {
        this.repository = repository;
    }

    @GetMapping
    public List<Empleado> listar() {
        return repository.findAll();
    }

    @GetMapping("/{id}")
    public ResponseEntity<Empleado> obtener(@PathVariable Long id) {
        return repository.findById(id)
                .map(ResponseEntity::ok)
                .orElse(ResponseEntity.notFound().build());
    }

    @PostMapping
    @ResponseStatus(HttpStatus.CREATED)
    public Empleado registrar(@Valid @RequestBody Empleado empleado) {
        return repository.save(empleado);
    }

    @PutMapping("/{id}")
    public ResponseEntity<Empleado> actualizar(@PathVariable Long id,
                                               @Valid @RequestBody Empleado datos) {
        return repository.findById(id).map(empleado -> {
            empleado.setNombres(datos.getNombres());
            empleado.setApellidos(datos.getApellidos());
            empleado.setCorreo(datos.getCorreo());
            empleado.setArea(datos.getArea());
            return ResponseEntity.ok(repository.save(empleado));
        }).orElse(ResponseEntity.notFound().build());
    }

    @DeleteMapping("/{id}")
    public ResponseEntity<Void> eliminar(@PathVariable Long id) {
        if (!repository.existsById(id)) {
            return ResponseEntity.notFound().build();
        }
        repository.deleteById(id);
        return ResponseEntity.noContent().build();
    }
}
